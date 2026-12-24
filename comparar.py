import json,subprocess
for p in subprocess.run(['git','diff','--name-only'],capture_output=True,text=True).stdout.split():
    if not p.endswith('.json'): continue
    a=json.loads(subprocess.run(['git','show','HEAD:'+p],capture_output=True,text=True).stdout); b=json.load(open(p))
    k=list(a['data'][0])[0]; A={i[k]:i for i in a['data']}; B={i[k]:i for i in b['data']}
    d=[c for c in A if c in B and A[c]!=B[c]]
    print('##',p,len(A),'->',len(B),'| novos',len(B.keys()-A.keys()),sorted(B.keys()-A.keys())[:60],'| removidos',len(A.keys()-B.keys()),sorted(A.keys()-B.keys())[:60],'| alterados',len(d))
    print('   fonte:',b['source'],'|',b['note'],'| antes:',a['note'])
    for c in d[:60]: print('  -',A[c]); print('  +',B[c])
    for c in sorted(B.keys()-A.keys())[:40]: print('  novo',B[c])
    for x in set(a)|set(b):
        if x not in('data','source','note','fetchedAt','count') and a.get(x)!=b.get(x): print('  extra',x,a.get(x),'->',b.get(x))
