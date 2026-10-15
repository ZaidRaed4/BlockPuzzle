# Blockout

An 8x8 block puzzle for mobile, made in unity.
drag three shapes onto the grid, clear a full row or column and score points

## How I built it

-Game logic separate from the UI
logic lives separately than visuals and a game controller script connects them both.

1. Scripts/Core : pure C# logic and rules with no visuals.
2. Scripts/View : UI scripts drawing everything and reporting player input.
3. Script/GameController : listens to the views, checks with Core classes, and tells views what show.

-Shapes are data
Each shape is a scriptable object with a text pattern of "X"s

-Drag and Drop
Uses unity pointer events. The shape grows and floats above the finger. While dragging, the grid shows where it will land and which lines will clear. It snaps when it fits and goes back to the tray when it doesn't.

-Rules
Rows and columns can clear at the same time. 
*Earn 1 point for ever block in the placed shape.
*Line Bonus = 10 * Line^2 * combo
*Each clear raises the combo by 1

-Bonus
Highscore || Place Sound Effect || Settings Option || Pause Menu || Line-Clear Animation || Game UI(instead of placeholders)

## What I would improve with more time

- Add Arabic Text
- More animations
- Fairer shape picking
- Better UI art
- More player engagment