// See https://aka.ms/new-console-template for more information
using Akka.Actor;
using Akka.Event;
using AkkaWordCounter;

Console.WriteLine("Hello, World!");

ActorSystem myActorSystem = ActorSystem.Create("LocalSystem");
myActorSystem.Log.Info("Hello from the actor LocalSystem");

Props myProps = Props.Create<HelloActor>();
IActorRef myActor = myActorSystem.ActorOf(myProps, "MyActor");
myActor.Tell("Hello world");

string whatsUp = await myActor.Ask<string>("What's up?");
Console.WriteLine(whatsUp);
await myActorSystem.Terminate();

