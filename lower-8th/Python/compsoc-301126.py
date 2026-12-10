a,b=[sorted(map(int,input().split()))for _ in"  "]
t = []
s = 0
for i in range(len(a)):
    t.append(b[i])
    t=list(filter(lambda x:x>=a[i],t))
    s=max(s,len(t))
print(s)

(a,b),t,s=[sorted(map(int,input().split()))for _ in"  "],[],0
for i in range(len(a)):t=list(filter(lambda x:x>=a[i],t+[b[i]]));s=max(s,len(t))
print(s)