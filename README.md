# Ramsey's Game (Sim) - CS20200 Project

## About
This project is a terminal-based implementation of the mathematical 
game called Sim, written in F#. The game is based on Ramsey Theory 
which guarantees that someone always loses, there are no draws.

## How the game works
- 6 points are connected by 15 possible lines
- You and the computer take turns picking a line
- The player who completes a triangle with their own lines loses
- You can choose to go first or let the computer go first

## How to run
Make sure you have .NET installed, then run:
dotnet run

## Computer strategy
The computer checks every available move before picking one.
It avoids any move that would complete a triangle.
If all moves are dangerous it has no choice but to lose.

## Example interaction
Welcome to Ramsey's Game!
Would you like to move first? (y/n): > y
It is your turn! Enter two dots to connect: > 1 4
