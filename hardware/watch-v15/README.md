# Watch enclosure v15

One-piece TPU enclosure, straps, two fastening nubs and keeper. This directory contains the latest documented watch fit trial, not a verified production enclosure.

- `PlayLink-Watch-v15.sc`: editable SolidCraft design.
- `PlayLink-Watch-v15.json`: readable feature-history source.
- `PlayLink-Right-Opening-v15.step`: exchange solid.
- `PlayLink-Right-Opening-v15.stl`: print mesh, millimetres, no colors.
- `PlayLink-Right-Opening-v15.png`: right-wall preview.

The hidden imported electronics reference was removed from the publication copy; the wearable solid's volume and bounds are unchanged. Manufacturer board drawings remain at their official source.

## Orientation

View the display face with the two-nub/keeper strap at the top:

| Watch direction | Model direction |
|---|---|
| Top, nub/keeper strap | −X |
| Bottom, adjustment-hole strap | +X |
| Right wall | +Y |
| Left wall | −Y |
| Up from strap surface | +Z |

## Dimensions and changes

| Feature | Current value |
|---|---|
| Flat overall extent | 203.7 × 48.4 × 21.5 mm |
| X bounds | −90.5 to +113.2 mm |
| Z bounds | −1.4 to +20.1 mm |
| Strap top surface | Z = 1 mm |
| Nominal internal pocket | 45 × 38 × 18.2 mm; not a verified board-fit measurement |
| Nominal snap aperture | 43 × 36 mm |
| Bottom-wall opening | 20.32 mm wide × 10.16 mm high; centered Y = 0, Z = 1 to 11.16 |
| Right-wall opening | 29.21 mm wide × 15.875 mm high; centered X = 0, Z = 1 to 16.875 |
| Opening corner radii | 0.5 mm |
| Keeper passage | 25.6 × 3.6 mm, 6 mm longitudinal depth |

V11 added the external upper reinforcing band to address reported TPU frame spreading. V12 rotated straps to X while keeping the pocket fixed. V13 added 12.7 mm to the bottom strap and its wall opening; v14 rounded the opening; v15 added the right-wall opening. The upper web above that right cutout is nominally 2.925 mm, so retention/flex must be retested. The openings are not confirmed alignments to measured speaker/button positions.

## Printing and fitting

Import the STL in millimetres at 100% scale. The flat underside is at Z −1.4 in CAD; place it on the build plate in the slicer. Check the integral keeper's bridge and the wall openings for support/bridging. Material hardness, nozzle, layer height, wall count and infill do not yet have a validated profile; use a TPU-capable setup and record the trial settings rather than treating an arbitrary profile as proven.

Test board/battery/speaker clearances gently. Keep battery insulation intact and avoid pressure or trapped wires. Review port/button access and strap retention before any wearable trial. Do not uniformly scale the case to change wrist fit: that also changes the electronics pocket, openings and fastener dimensions.

CAD verification: one closed body, 301 faces, volume 22547.345792 mm³. The existing case-to-band partial tangent-chain fillet warning is retained; STL export reported eight narrow-triangle-angle warnings. These are documented mesh-quality limits, not proof of a failed print or proof of physical suitability.
