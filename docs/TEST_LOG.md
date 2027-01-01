# Test log

Unity needs a signed-in licence, so the game itself was **not run** during this work. Everything that could be checked without it was, as listed here. All results are from 1 January 2027.

## While building

| Checked | Result | What was done |
|---|---|---|
| First run of the rule tests | 23 of 24 passed | The normal computer lasted almost as long as the hard one (67 s and 77 s). Normal was made slower to react and less accurate. |
| Computer levels again | Passed | Typical survival: standing still 12 s, easy 24 s, normal 55 s, hard 77 s. |
| First compile against Unity 6000.0.85f2 | 1 error | The ground check used a Unity function that doesn't exist. Replaced with the right one. |
| Second compile, desktop and browser | Passed | 0 errors. |
| Scene and prefab files | Passed | Every internal reference resolves, with no duplicate or orphaned asset files. |
| Layout drawing from the game's own sizes | Looked right | Players stand on the floor inside the view, and hit areas match the pictures. This was a drawing, not the running game. |

## Final run

| Test | Result |
|---|---|
| Rule tests (`dotnet test tools/CoreTests`) | **24 of 24 passed** |
| Compile for desktop, with the play tests | **0 errors** |
| Compile for browser, with the play tests | **0 errors** |

The rule tests cover:

- **Bugs:** double deaths, safe corners, and visibility at six window shapes.
- **Rules:** health, shields, healing, dashing, ties and who wins.
- **Balance:** rising difficulty, when meteor types appear, and 40 simulated matches for each computer level. Simulated matches leave out power-ups and jumping.
- **Sound:** every generated sound is audible and doesn't distort.

## Not tested yet

These need Unity:

- [ ] Open the project in Unity 6000.0.85f2 and check the Console has no errors.
- [ ] Run the three play tests in the Test Runner.
- [ ] Play one match against the computer and one with two players.
- [ ] Check that movement feels good, and that animation, sound, potions, pause and rematch work.
- [ ] Build and open the browser version.
