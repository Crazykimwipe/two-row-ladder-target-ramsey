# The asymptotic target Ramsey number of the two-row ladder

Naoki Yoshida · Preprint v1.0.0 · 2 December 2026

For the ladder with two rows and t columns, the target Ramsey number divided by t tends to the square root of ten. The proof combines a star-colouring lower bound with a fractional allocation and packing argument for arbitrary two-colourings.

[Read the paper (PDF)](Yoshida-The-asymptotic-target-Ramsey-number-of-the-two-row-ladder-v1.0.0.pdf) · [LaTeX source](paper.tex)

## Verify Lemma 3

Run `node verify-joint-prices.mjs` from this directory. The program checks 2,745,429 boxes. The independent C# verifier uses different coordinates and checks 2,757,829 boxes. Compile it with `csc /optimize+ /checked+ CheckTwoColours.cs` and run the resulting executable. Neither program requires external packages.

To build the paper, run `pdflatex paper.tex` twice.
