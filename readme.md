# Tiimley Threading and CSV Reading Task
## Ethan Martin

Hey guys, here's my attempt at the programing task. I've setup my solution as a dotNet minial API, in hopes that I could expand it to accept csv files through a PUT request and send websocket connections out when each event was finished running. Unfortunately I did not get the time to complete all of that :(. What I did manage to complete was to build out the /threads/hardcoded endpoint.

This takes a GET request and processes the threads.csv included with the task spec. It reads each line and builds a run specification that is used to spin up seperate tasks to complete each thread and log its time of completion. Each event that occurs in these runs is logged and stored as a thread event. The list of thread events is then stored and mapped into the format that was shown in the PDF, with each line showing when a thread completed. At the end it adds a final line with the total runtime of the whole program.

I also added a small set of unit tests just to check that the runner logic works properly (things like making sure dependencies wait for each other, and that the wall time is what you’d expect). If I had more time I’d add the CSV upload endpoint, async runs, and a websocket hub to push out events as they happen. But for now the core threading logic and the hardcoded endpoint are there and working.

## How to run
To run this project. Simply run:
```
dotnet build 
dotnet run --project Tiimely.Api
```

and head to /docs to call through the swagger.