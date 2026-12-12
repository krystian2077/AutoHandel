import logging; logging.getLogger("pdfminer").setLevel(logging.ERROR)
import re, glob, subprocess, json, sys, html, os, pathlib, shutil
# usage: python build.py <src_dir> <out_dir> [pass2]
SRC=os.path.abspath(sys.argv[1]).replace('\\','/'); OUT=os.path.abspath(sys.argv[2]).replace('\\','/')
os.makedirs(OUT,exist_ok=True)
CHROME=os.environ.get('CHROME') or shutil.which('google-chrome') or shutil.which('chrome') or r'C:\Program Files\Google\Chrome\Application\chrome.exe'
def url(p): return pathlib.Path(p).as_uri()
parts=[open(f,encoding='utf-8').read() for f in sorted(glob.glob(SRC+'/[0-9]*.html'))]
body='\n'.join(parts)
# assign ids & collect headings
heads=[]; n=[0]
def rep(m):
    tag,attrs,inner=m.group(1),m.group(2),m.group(3)
    n[0]+=1; hid=f'h{n[0]}'
    if tag=='h1' and not attrs: return m.group(0)
    nm=re.search(r'<span class="num">(?:Rozdział|Załącznik) (\w+)</span>',inner)
    text=re.sub(r'<span class="num">.*?</span>','',inner)
    text=html.unescape(re.sub(r'<[^>]+>','',text)).strip()
    key=text
    if nm: text=nm.group(1)+'. '+text
    kind='c' if tag=='h1' else 's'
    if 'class="part"' in attrs: kind='p'
    heads.append((kind,text,hid,key))
    return f'<{tag}{attrs} id="{hid}">{inner}</{tag}>'
body=re.sub(r'<(h1|h2)((?:\s+class="[^"]*")?)>(.*?)</\1>',rep,body,flags=re.S)
# part markers: <div class="part" data-title="..."> -> add toc entries
def partrep(m):
    heads_insert.append(m.group(1)); return m.group(0)
pages=json.load(open(OUT+'/pages.json')) if len(sys.argv)>3 and sys.argv[3]=='pass2' else {}
items=[]
for kind,text,hid,key in heads:
    pg=pages.get(hid,'')
    if kind=='p':
        items.append(f'<li class="p"><span>{html.escape(text)}</span></li>')
    else:
        items.append(f'<li class="{kind}"><a href="#{hid}">{html.escape(text)}</a><span class="dots"></span><span class="pg">{pg}</span></li>')
toc='<section class="toc"><h1 class="tocT">Spis treści</h1><ol>'+'\n'.join(items)+'</ol><p style="color:#fff;font-size:2pt">KONIECSPISU</p></section>'
body=body.replace('<!--TOC-->',toc)
doc=f'<!doctype html><html lang="pl"><head><meta charset="utf-8"><title>AutoHandel – dokumentacja projektu</title><link rel="stylesheet" href="{url(SRC+'/style.css')}"></head><body>{body}</body></html>'
open(OUT+'/index.html','w',encoding='utf-8').write(doc)
pdf=OUT+'/AutoHandel-dokumentacja.pdf'
subprocess.run([CHROME,'--headless=new','--no-sandbox','--disable-gpu','--no-pdf-header-footer','--generate-pdf-document-outline',f'--print-to-pdf={pdf}',url(OUT+'/index.html')],check=True,capture_output=True)
# find pages
import pypdfium2 as pdfium
D=pdfium.PdfDocument(pdf)
texts=[D[i].get_textpage().get_text_range() for i in range(len(D))]
print('pages',len(texts))
start=0
for i,t in enumerate(texts):
    if 'KONIECSPISU' in t: start=i+1
# skip toc pages: find first page after toc containing first chapter heading
res={}; cur=start
def norm(s): return re.sub(r'[\W_]+','',s).lower()
for kind,text,hid,key in heads:
    key=norm(key)[:40]
    for j in range(cur,len(texts)):
        if key in norm(texts[j]):
            res[hid]=j+1; cur=j; break
    else:
        print('NOTFOUND',text)
json.dump(res,open(OUT+'/pages.json','w'))
