"""Offline validation. No Maya or Unity runtime required."""
from pathlib import Path
import sys, json, math, collections
ROOT=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(ROOT/"Maya"))
from HoloCoinV2_Model import build_geometry

def cross(a,b):
    return (a[1]*b[2]-a[2]*b[1],a[2]*b[0]-a[0]*b[2],a[0]*b[1]-a[1]*b[0])
def sub(a,b):
    return tuple(x-y for x,y in zip(a,b))
meshes=build_geometry()
data={"parts":[m.data() for m in meshes]}
for p in [ROOT/"Maya/HoloCoinGeometry.json",ROOT/"Assets/HoloCoinV2/HoloCoinGeometry.json"]:
    assert json.loads(p.read_text()) == data, str(p)
for m in meshes:
    assert all(math.isfinite(x) for v in m.v for x in v)
    assert len(m.t)%3==0
    assert len(m.t)>0
    for i in range(0,len(m.t),3):
        a,b,c=m.t[i:i+3]
        assert min(a,b,c)>=0 and max(a,b,c)<len(m.v)
        x,y,z=[m.v[j] for j in (a,b,c)]
        area=.5*math.sqrt(sum(u*u for u in cross(sub(y,x),sub(z,x))))
        assert area>1e-10,(m.name,i,area)
    print(m.name,len(m.v),"vertices",len(m.t)//3,"triangles")
allv=[v for m in meshes for v in m.v]
assert abs(max(math.hypot(x,y) for x,y,z in allv)-.25)<1e-7
assert abs(max(v[2] for v in allv)-min(v[2] for v in allv)-.02)<1e-7
assert sum(len(m.t)//3 for m in meshes)<1000
# Check the closed note and outer sectors have each undirected edge shared by two triangles.
# Geometry is created sequentially by the generator, so the first 8 sectors are self-contained.
def closed(m, start, end):
    edges=collections.Counter()
    orient=collections.Counter()
    for a,b,c in zip(*[iter(m.t[start:end])]*3):
        for u,v in [(a,b),(b,c),(c,a)]:
            edges[tuple(sorted((u,v)))]+=1
            orient[(u,v)]+=1
    assert all(x==2 for x in edges.values())
    assert all(orient[(a,b)]==orient[(b,a)] for a,b in edges)
closed(meshes[0],0,8*(6*8+4)*3)
# White flat features: 4*8*2 + 8*2 triangles.
closed(meshes[1],(4*8*2+8*2)*3,len(meshes[1].t))
print("PASS: deterministic JSON; finite/indexed/nondegenerate triangles; ring and note closed; size 0.5 m x 0.02 m; triangle budget.")
