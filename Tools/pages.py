from pathlib import Path
import shutil,gzip,re
src=Path('Builds/Web')
out=Path('Builds/Pages')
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