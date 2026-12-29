from pathlib import Path
import shutil,gzip,re
src=Path('Builds/Web')
import tempfile
from subprocess import check_output
from sys import argv
publish=argv[1:]==['--stage-pages']
temp=tempfile.TemporaryDirectory(dir='Builds') if publish else None
out=Path(temp.name) if publish else Path('Builds/Pages')
out.mkdir(exist_ok=True)
html=(src/'index.html').read_text('utf8').replace('Build/','')
assert not any(out.iterdir()), 'Use an empty Builds/Pages directory'
for f in (src/'Build').iterdir():
 if f.name not in html:continue
 if '.data.' not in f.name:shutil.copyfile(f,out/f.name);continue
 data=f.read_bytes()
 assert gzip.decompress(data).startswith(b'UnityWebData')
 parts=[]
 for i in range(0,len(data),16000000):
  file=out/(f.stem+'.'+str(len(parts))+'.bin')
  file.write_bytes(data[i:i+16000000]);parts.append(file.name)
 assert b''.join((out/p).read_bytes() for p in parts)==data
 html=html.replace('"'+f.name+'"','bundle').replace(' const instance=',''' let count=0;
 const files='''+str(parts)+''';
 msg.textContent='Baixando o campo de batalha...';
 const chunks=await Promise.all(files.map(async name=>{
   const result=await fetch(name);
   if(!result.ok)throw Error('Falha no download de '+name);
   const chunk=await result.blob();
   bar.value=.6*(++count)/files.length;
   return chunk;
 }));
 const bundle=URL.createObjectURL(new Blob(chunks,{type:"application/octet-stream"}));
 chunks.length=0;
 const instance=''').replace('bar.value=n;', 'bar.value=.6+.4*n;').replace('Math.round(n*100)','Math.round(bar.value*100)').replace(" byId('cover')"," URL.revokeObjectURL(bundle);byId('cover')")
html=html.replace('Para computador com teclado e mouse.','Teclado e mouse &middot; 55 MB &middot; Enter inicia o duelo.').replace('</footer>', ' &nbsp; F4 &middot; treino do eclipse</footer>')
(out/'index.html').write_text(html,'utf8')
print([f.name for f in out.iterdir()])
if publish:
 version=re.search(r'productVersion: "([0-9.]+)"',html).group(1)
 assert ('"'+version+'"') in Path('Assets/Scripts/Edition.cs').read_text()
 assert Path('Library/WebStatus.txt').read_text()=='OK'
 assert 'dataUrl: bundle' in html and len(parts)>0
 wasm,=out.glob('*.wasm.unityweb')
 assert gzip.decompress(wasm.read_bytes()).startswith(bytes([0])+b'asm')
 assert len(list(out.glob('*.loader.js')))==len(list(out.glob('*.framework.js.unityweb')))==1
 files={f.name for f in out.iterdir()}
 assert all(n in html for n in files-{'index.html'})
 old=set(check_output(['git','ls-files'],text=True).splitlines())
 obsolete={n for n in old-files if re.fullmatch(r'[0-9a-f]{32}\.(?:loader\.js|framework\.js\.unityweb|wasm\.unityweb|data\.[0-9]+\.bin)',n)}
 dirty=set(check_output(['git','diff','--name-only','HEAD'],text=True).splitlines())
 assert not dirty.intersection(files|obsolete), 'Commit local changes to web files first'
 for n in sorted(files):
  shutil.copyfile(out/n,n)
 for n in obsolete:
  Path(n).unlink()
 temp.cleanup()
 print('Pages ready',version)
