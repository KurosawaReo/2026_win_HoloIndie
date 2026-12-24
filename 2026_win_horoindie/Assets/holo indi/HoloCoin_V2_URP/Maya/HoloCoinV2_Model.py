# -*- coding: utf-8 -*-
"""Texture-free HoloCoin V2. Run in Maya Python, or CLI to export the shared JSON/OBJ."""
import math
import json
import os
import sys

TAU = 2 * math.pi

class Mesh:
    def __init__(self, name):
        self.name = name
        self.v = []
        self.t = []

    def vert(self, x, y, z):
        self.v.append([round(x, 7), round(y, 7), round(z, 7)])
        return len(self.v) - 1

    def tri(self, a, b, c):
        self.t.extend([a, b, c])

    def quad(self, a, b, c, d):
        self.tri(a, b, c)
        self.tri(a, c, d)

    def arc(self, inner, outer, start, sweep, steps, depth=0, z=0):
        """Ring sector, with caps for closed extrusions."""
        base = len(self.v)
        layers = 2 if depth else 1
        for k in range(layers):
            zz = z + ((k - .5) * depth if depth else 0)
            for i in range(steps + 1):
                a = math.radians(start + sweep * i / steps)
                for r in (inner, outer):
                    self.vert(r * math.cos(a), r * math.sin(a), zz)
        stride = 2 * (steps + 1)
        for i in range(steps):
            a = base + 2*i
            b = a+1
            c = a+2
            d = a+3
            if depth:
                self.quad(a,c,d,b)
                self.quad(a+stride,b+stride,d+stride,c+stride)
                self.quad(b,d,d+stride,b+stride)
                self.quad(c,a,a+stride,c+stride)
            else:
                self.quad(a,b,d,c)
        if depth and sweep < 359.999:
            a=base
            self.quad(a,a+1,a+1+stride,a+stride)
            a=base+steps*2
            self.quad(a+1,a,a+stride,a+1+stride)

    def polygon(self, poly, depth=0, z=0):
        # Ear clipping; polygon vertices in CCW order.
        if sum(a[0]*b[1]-b[0]*a[1] for a,b in zip(poly,poly[1:]+poly[:1])) < 0:
            poly=list(reversed(poly))
        def cross(a,b,c):
            return (b[0]-a[0])*(c[1]-a[1])-(b[1]-a[1])*(c[0]-a[0])
        left=list(range(len(poly)))
        faces=[]
        while len(left)>3:
            for p,b in enumerate(left):
                a,c=left[p-1],left[(p+1)%len(left)]
                if cross(poly[a],poly[b],poly[c]) <= 1e-12:
                    continue
                if any(min(cross(poly[a],poly[b],poly[j]),cross(poly[b],poly[c],poly[j]),cross(poly[c],poly[a],poly[j])) >= -1e-12
                       for j in left if j not in (a,b,c)):
                    continue
                faces.append((a,b,c))
                left.pop(p)
                break
            else:
                raise ValueError("Invalid polygon")
        faces.append(tuple(left))
        n=len(poly)
        base=len(self.v)
        for x,y in poly:
            self.vert(x,y,z-depth/2)
        if depth:
            for x,y in poly:
                self.vert(x,y,z+depth/2)
        for a,b,c in faces:
            if depth:
                self.tri(base+c,base+b,base+a)
                self.tri(base+n+a,base+n+b,base+n+c)
            else:
                self.tri(base+a,base+b,base+c)
        if depth:
            for i in range(n):
                j=(i+1)%n
                self.quad(base+i,base+j,base+j+n,base+i+n)

    def disc(self, r, n=64):
        center=self.vert(0,0,0)
        for i in range(n):
            a=TAU*i/n
            self.vert(r*math.cos(a),r*math.sin(a),0)
        for i in range(n):
            self.tri(center,center+1+i,center+1+(i+1)%n)

    def data(self):
        return {"name":self.name,"vertices":[k for v in self.v for k in v],"triangles":self.t}

def build_geometry():
    pink, white, glass = Mesh("PinkRing"), Mesh("WhiteNote"), Mesh("GlassDisc")
    # 50 cm outer diameter; 2 cm overall depth.
    for i in range(8):
        pink.arc(.221,.25,i*45+3,39,6,.020)
    pink.arc(.207,.210,0,360,64)
    for i in range(4):
        white.arc(.181,.190,i*90+10,60,8)
    for i in range(8):
        white.arc(.193,.201,i*45-1.1,2.2,1)
    # Two connected beamed notes. Head curves and stems share one outline.
    poly=[(-.058,.107),(.108,.140)]
    def head(cx,cy):
        return [(cx+.045*math.cos(math.radians(-305*i/16)),
                 cy+.030*math.sin(math.radians(-305*i/16))) for i in range(17)]
    poly += head(.063,-.035)
    # The arc ends at +55 degrees. Connect to the inner edge of the stem.
    poly += [(.063+.045*math.cos(math.radians(55)),.103),(-.039,.077)]
    poly += head(-.084,-.069)
    poly += [(-.058,-.069+.030*math.sin(math.radians(55))+.004)]
    # Center the silhouette visually.
    white.polygon([(x+.003,y-.015) for x,y in poly],.016)
    glass.disc(.177)
    return [pink,white,glass]

def export_files(directory):
    meshes=build_geometry()
    os.makedirs(directory,exist_ok=True)
    with open(os.path.join(directory,"HoloCoinGeometry.json"),"w",encoding="utf-8") as f:
        json.dump({"parts":[m.data() for m in meshes]},f,separators=(",",":"))
    with open(os.path.join(directory,"HoloCoinV2_cm.obj"),"w",encoding="utf-8") as f:
        f.write("# centimeters; XY face, Z thickness\nmtllib HoloCoinV2.mtl\n")
        offset=1
        for m in meshes:
            f.write("o "+m.name+"\nusemtl "+m.name+"\n")
            for x,y,z in m.v:
                f.write("v %.5f %.5f %.5f\n"%(100*x,100*y,100*z))
            for i in range(0,len(m.t),3):
                f.write("f %d %d %d\n"%tuple(offset+j for j in m.t[i:i+3]))
            offset+=len(m.v)
    with open(os.path.join(directory,"HoloCoinV2.mtl"),"w",encoding="utf-8") as f:
        for name,rgb,alpha in [("PinkRing",(1,.18,.49),1),("WhiteNote",(1,.91,.97),1),("GlassDisc",(1,.3,.56),.15)]:
            f.write("newmtl %s\nKd %s %s %s\nd %s\nillum 1\n\n"%(name,*rgb,alpha))
    print("Exported",sum(len(m.t)//3 for m in meshes),"triangles")

def create_in_maya():
    import maya.cmds as cmds
    import maya.api.OpenMaya as om
    meshes=build_geometry()
    group=cmds.group(empty=True,name="HoloCoinV2")
    # OpenMaya mesh coordinates always use centimeters internally.
    for m in meshes:
        tr=cmds.createNode("transform",name=m.name,parent=group)
        sel=om.MSelectionList()
        sel.add(tr)
        parent=sel.getDependNode(0)
        points=[om.MPoint(x*100,y*100,z*100) for x,y,z in m.v]
        fn=om.MFnMesh()
        fn.create(points,[3]*(len(m.t)//3),m.t,parent=parent)
        cmds.rename(fn.fullPathName(),m.name+"Shape")
        color={"PinkRing":(1,.12,.42),"WhiteNote":(1,.9,.96),"GlassDisc":(1,.3,.55)}[m.name]
        shader=cmds.shadingNode("surfaceShader",asShader=True,name=m.name+"_Preview")
        cmds.setAttr(shader+".outColor",*color,type="double3")
        if m.name=="GlassDisc":
            cmds.setAttr(shader+".outTransparency",.85,.85,.85,type="double3")
        sg=cmds.sets(renderable=True,noSurfaceShader=True,empty=True,name=shader+"SG")
        cmds.connectAttr(shader+".outColor",sg+".surfaceShader",force=True)
        cmds.sets(tr,edit=True,forceElement=sg)
    cmds.select(group)
    print("HoloCoinV2 created:",group)
    return group

if __name__=="__main__":
    if "--export" in sys.argv:
        export_files(sys.argv[sys.argv.index("--export")+1])
    else:
        create_in_maya()
