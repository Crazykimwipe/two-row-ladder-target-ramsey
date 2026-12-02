// Standalone integer proof in mean-price / half-price-mass coordinates.
// Compile with csc /optimize+ /checked+ CheckTwoColours.cs, then run CheckTwoColours.
using System;

public static class CheckTwoColours
{
    const long Scale = 100000;
    const long RootTenLower = 316227;
    const long InverseRootUpper = 31623;
    static readonly int[,] Directions = { {1,0}, {0,1}, {1,1}, {1,2}, {2,1} };
    static readonly long[] Lower = {18377,0,0,0,0};
    static readonly long[] Upper = {25000,31623,31623,31623,31623};
    static readonly long[] Endpoints = new long[6];
    static readonly long[] Histogram = new long[9];
    static readonly long[] Gains = new long[9];
    static long visited, leaves;
    static int maxDepth;

    static long Short(long x)
    {
        return Math.Min(x, 9*x*x/(2*Scale));
    }

    static bool Excluded()
    {
        long eMin=Lower[0], eMax=Upper[0];
        long wrMin=Math.Max(Lower[1],Lower[2]), wbMin=Math.Max(Lower[3],Lower[4]);
        if(wrMin>Upper[1] || wbMin>Upper[3] ||
           wrMin>=InverseRootUpper || wbMin>=InverseRootUpper) return true;
        long redNeed=Scale/20-eMax+Short(eMin) +
            ((45*Scale/100-Short(eMin))*(RootTenLower*wrMin/Scale))/Scale;
        long blueNeed=Scale/20+((eMin-Scale/20)*(RootTenLower*wbMin/Scale))/Scale;
        if(redNeed>=Upper[1] || blueNeed>=Upper[3]) return true;

        // s=w-z and h=w+z, where 2z is the mass priced 1/2.
        long sr=Upper[1]-Lower[2], hr=Upper[1]+Math.Min(Upper[1],Upper[2]);
        long sb=Upper[3]-Lower[4], hb=Upper[3]+Math.Min(Upper[3],Upper[4]);
        Endpoints[0]=0; Endpoints[1]=sr; Endpoints[2]=hr;
        Endpoints[3]=Scale-hb; Endpoints[4]=Scale-sb; Endpoints[5]=Scale;
        Array.Sort(Endpoints);
        Array.Clear(Histogram,0,9);
        for(int i=1;i<6;i++)
        {
            long width=Endpoints[i]-Endpoints[i-1];
            if(width==0) continue;
            int redI=(Endpoints[i]<=sr ? 2 : Endpoints[i]<=hr ? 1 : 0);
            int blueI=(Endpoints[i-1]>=Scale-sb ? 2 : Endpoints[i-1]>=Scale-hb ? 1 : 0);
            for(int j=1;j<6;j++)
            {
                long height=Endpoints[j]-Endpoints[j-1];
                if(height==0) continue;
                int redJ=(Endpoints[j]<=sr ? 2 : Endpoints[j]<=hr ? 1 : 0);
                int blueJ=(Endpoints[j-1]>=Scale-sb ? 2 : Endpoints[j-1]>=Scale-hb ? 1 : 0);
                int key=3*Math.Min(2,redI+redJ)+Math.Min(2,blueI+blueJ);
                Histogram[key]+=width*height;
            }
        }
        for(int d=0;d<Directions.GetLength(0);d++)
        {
            int r=Directions[d,0], b=Directions[d,1];
            Array.Clear(Gains,0,9);
            long allRed=0;
            for(int i=0;i<9;i++)
            {
                int red=r*(i/3), blue=b*(i%3);
                allRed+=red*Histogram[i];
                Gains[4+blue-red]+=Histogram[i];
            }
            // Direct Lagrange upper bounds, evaluated at every integer blue price.
            long threshold=4*Scale*(r*redNeed+b*blueNeed);
            long premium=0, higherMass=0;
            for(int eta=4;eta>=-4;eta--)
            {
                long bound=allRed+premium+2*Scale*eta*(eta>=0?eMax:eMin);
                if(bound<=threshold) return true;
                higherMass+=Gains[4+eta];
                premium+=higherMass;
            }
        }
        return false;
    }

    static void Visit(int depth)
    {
        visited++;
        maxDepth=Math.Max(maxDepth,depth);
        if(Excluded()) {leaves++;return;}
        int axis=0;
        for(int j=1;j<5;j++)
        {
            // Only the choice of subdivision axis uses these fixed priorities.
            int priority=j%2==1?2:1, best=axis==0?2:(axis%2==1?2:1);
            if(priority*(Upper[j]-Lower[j])>best*(Upper[axis]-Lower[axis])) axis=j;
        }
        long lo=Lower[axis],hi=Upper[axis],mid=(lo+hi)/2;
        if(mid==lo) throw new Exception("Uncertified box at integral resolution");
        Upper[axis]=mid; Visit(depth+1); Upper[axis]=hi;
        Lower[axis]=mid; Visit(depth+1); Lower[axis]=lo;
    }

    public static void Main()
    {
        if(RootTenLower*RootTenLower>=10*Scale*Scale ||
           10*InverseRootUpper*InverseRootUpper<=Scale*Scale) throw new Exception("Root bounds");
        Visit(0);
        Console.WriteLine("CERTIFIED boxes={0} leaves={1} maximumDepth={2}",visited,leaves,maxDepth);
    }
}

