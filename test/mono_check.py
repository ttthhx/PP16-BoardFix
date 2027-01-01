import ctypes as c, os, sys
from pathlib import Path
game=Path(sys.argv[1])
root=Path(__file__).resolve().parent
managed=game/'PummelParty_Data'/'Managed'
core=game/'BepInEx'/'core'
plugins=root.parent/'BepInEx'/'plugins'
mono=game/'MonoBleedingEdge'
os.environ['MONO_PATH']=os.pathsep.join(str(x) for x in (managed,core,plugins))
dll=c.CDLL(str(mono/'EmbedRuntime'/'mono-2.0-bdwgc.dll'))
P,S,I=c.c_void_p,c.c_char_p,c.c_int
def bind(name,ret,*args):
    f=getattr(dll,name)
    f.restype=ret
    f.argtypes=args
    return f
bind('mono_set_dirs',None,S,S)(bytes(str(managed),'utf8'),bytes(str(mono/'etc'),'utf8'))
bind('mono_set_assemblies_path',None,S)(os.environ['MONO_PATH'].encode())
domain=bind('mono_jit_init_version',P,S,S)(b'PP16Test', b'v4.0.30319')
def unexpected_render(obj, active):
    os._exit(2)
stub=c.CFUNCTYPE(None, P, I)(unexpected_render)
bind("mono_add_internal_call",None,S,P)(b"UnityEngine.GameObject::SetActive",stub)
exe=root/'Check.exe'
assembly=bind('mono_domain_assembly_open',P,P,S)(domain,str(exe).encode())
assert assembly
args=(S*4)(*[str(x).encode() for x in (exe,core,managed,plugins)])
result=bind('mono_jit_exec',I,P,P,I,c.POINTER(S))(domain,assembly,4,args)
sys.exit(result)

