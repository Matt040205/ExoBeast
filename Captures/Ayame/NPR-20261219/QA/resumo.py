import csv,statistics as stats,math,sys
from pathlib import Path
from collections import defaultdict
p=Path(sys.argv[1])
rows=list(csv.DictReader((p/'samples.csv').open()))
groups=defaultdict(list)
for r in rows: groups[int(r['actors']),r['mode']].append(r)
output=[]
for (n,mode),rr in groups.items():
    d=dict(actors=n,mode=mode,frames=len(rr))
    for field in ('frame_ms','cpu_render_ms','gpu_ms','marker_ms','marker_gpu_ms','draws','setpass','triangles','used_bytes','gc_bytes'):
        a=sorted(float(r[field]) for r in rr)
        d[field+'_p50']=round(stats.median(a),4)
        d[field+'_p95']=round(a[math.ceil(.95*len(a))-1],4)
        if field in ('frame_ms','marker_ms','marker_gpu_ms'):
            for series in ('1','2','3'):
                b=[float(r[field]) for r in rr if r['series']==series]
                if b:d[field+'_med'+series]=round(stats.median(b),4)
    output.append(d)
    print(n,mode,len(rr),*[str(d[f+'_p50'])+'/'+str(d[f+'_p95']) for f in ('frame_ms','cpu_render_ms','gpu_ms','marker_ms','marker_gpu_ms')],*[d[f+'_p50'] for f in ('draws','setpass','triangles','used_bytes','gc_bytes')])
if len(output)==16 and all(d['frames']==900 for d in output):
    with (p/'resumo.csv').open('w',newline='') as f:
        writer=csv.DictWriter(f,fieldnames=output[0].keys())
        writer.writeheader()
        writer.writerows(output)
