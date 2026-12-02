// Integer interval certificate for simultaneous failure of the two long-colour schedules.
// Run with Node.js. Masses in box coordinates are multiples of 1/S.
import assert from "node:assert/strict";

const S=1_000_000, totalPrice=632456;
const root=[183772,250000,0,316228,0,totalPrice,0,316228,0,totalPrice];
const directions=[[1,0],[0,1],[1,1],[2,1],[1,2]];
const orders=directions.map(([r,b])=>Array.from({length:9},(_,i)=>i)
  .map(i=>[i,b*(i%3)-r*Math.floor(i/3)]).sort((i,j)=>j[1]-i[1]));
const floorRatio=(a,b)=>Math.floor(a/b);
function short(e){return Math.min(e,floorRatio(9*e*e,2*S));}

function normalize(a) {
  const redLoss=50000-a[1]+short(a[0]);
  const loss=[redLoss,50000];
  const shortUpper=Math.min(a[1],Math.ceil(9*a[1]*a[1]/(2*S)));
  const long=[450000-shortUpper,a[0]-50000];
  for(let t=0;t<2;t++){
    const j=2+4*t;
    const degree=floorRatio(long[t]*3162277,S);
    // The total covered edge mass cannot exceed the mean vertex price.
    const minSum=degree>=S ? 3*S : Math.max(0,floorRatio(2*loss[t]*S,S-degree));
    a[j]=Math.max(a[j],minSum-a[j+3]);
    a[j+2]=Math.max(a[j+2],a[j],minSum-a[j+1]);
    a[j+1]=Math.min(a[j+1],a[j+3],totalPrice-a[j+2]);
    a[j+3]=Math.min(a[j+3],totalPrice-a[j]);
    if(a[j]>a[j+1] || a[j+2]>a[j+3])return false;
  }
  return true;
}

function separate(a){
  const [e,f,s,Sr,h,Hr,v,Sb,k,Hb]=a;
  const ur=Math.min(S,floorRatio(3162277*(s+h),2*S));
  const ub=Math.min(S,floorRatio(3162277*(v+k),2*S));
  const small=short(e);
  const red=50000-f+small+floorRatio((450000-small)*ur,S);
  const blue=50000+floorRatio((e-50000)*ub,S);
  // Countermonotone coupling of the *upper* marginals. Lengths are integers.
  const cuts=[0,Sr,Hr,S-Hb,S-Sb,S].sort((x,y)=>x-y);
  const cells=[0,0,0,0,0,0,0,0,0],len=[],pr=[],pb=[];
  for(let j=1;j<cuts.length;j++){
    if(cuts[j]===cuts[j-1])continue;
    const left=cuts[j-1];
    len.push(cuts[j]-left);
    pr.push(left<Sr?2:left<Hr?1:0);
    pb.push(left<S-Hb?0:left<S-Sb?1:2);
  }
  for(let i=0;i<len.length;i++)for(let j=0;j<=i;j++){
    cells[3*Math.min(2,pr[i]+pr[j])+Math.min(2,pb[i]+pb[j])] +=
        len[i]*len[j]*(i===j?1:2);
  }
  const baseline=cells[3]+cells[4]+cells[5]+2*(cells[6]+cells[7]+cells[8]);
  for(let d=0;d<directions.length;d++){
    const [r,b]=directions[d];
    let supply=r*baseline, used=0;
    for(const [i,g] of orders[d]){
      const room=2*S*(g>0?f:e)-used;
      if(room<=0)break;
      const amount=Math.min(cells[i],room);
      supply+=amount*g;
      used+=amount;
    }
    if(supply<=4*S*(r*red+b*blue))return d;
  }
  return -1;
}
function run() {
  let count=0, empty=0, maxDepth=0;
  const separated=Array(directions.length).fill(0);
  const stack=[[root,0]];
  while(stack.length){
    const [a,depth]=stack.pop();count++;
    maxDepth=Math.max(maxDepth,depth);
    if(!normalize(a)){empty++;continue;}
    const d=separate(a);
    if(d>=0){separated[d]++;continue;}
    const weight=[1.7,1,.85,1,.85];
    let axis=0;
    for(let i=1;i<5;i++)
      if((a[2*i+1]-a[2*i])*weight[i]>(a[2*axis+1]-a[2*axis])*weight[axis])axis=i;
    const j=axis*2,mid=Math.floor((a[j]+a[j+1])/2);
    if(mid===a[j]) throw Error("unresolved integer box "+JSON.stringify(a));
    const other=a.slice();other[j]=mid;a[j+1]=mid;
    stack.push([a,depth+1],[other,depth+1]);
    if(count%50_000_000===0)console.log("visited",count,"depth",maxDepth);
  }
  console.log(JSON.stringify({count,empty,separated,maxDepth}));
}
assert.ok(3162277**2<10*S*S && 316228**2*10>S*S);
run();

