using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Zork
{
    enum Commands
    {
        QUIT,
        LOOK,
        NORTH,
        SOUTH,
        EAST,
        WEST,
        UNKNOWN
    }

    

    class Program
    {


        private static bool IsDirection(Commands command) => Directions.Contains(command);
        private static readonly List<Commands> Directions = new List<Commands> { Commands.NORTH, Commands.SOUTH, Commands.EAST, Commands.WEST };
        private static Room[,] rooms;
        private static (int row, int column) location = (1, 1);
        public static Room currentRoom
        {
            get
            {
                if((location.row < rooms.GetLength(0) && location.row >= 0) && (location.column < rooms.GetLength(1) && location.column >= 0))
                    return rooms[location.row, location.column];
                return currentRoom;
            }
        }

        static void Main(string[] args)
        {
            InitializeRoomDescriptions();
            
            Console.WriteLine("Welcome to Zork!");

            Room previousRoom = null;

            Commands command = Commands.UNKNOWN;

            while (command != Commands.QUIT)
            {
                Console.WriteLine(currentRoom.name);
                if(previousRoom != currentRoom)
                {
                    Console.WriteLine(currentRoom.description);
                    previousRoom = currentRoom;
                }

                Console.Write("> ");
                command = ToCommand(Console.ReadLine().Trim());

                string outputString = "";
                switch(command)
                {
                    case Commands.LOOK:
                        Console.WriteLine(currentRoom.description);
                        break;
                    case Commands.NORTH:
                    case Commands.SOUTH:                       
                    case Commands.EAST:                      
                    case Commands.WEST:
                        outputString = "You moved " + command.ToString();
                        outputString = (Move(command) ? outputString : "This way is shut!");
                        break;
                    case Commands.QUIT:
                        Console.WriteLine("Thank you for playing!");
                        System.Environment.Exit(0);
                        break;
                    default: //Invalid
                        outputString = "Unknown command";
                        break;
                }


                Console.WriteLine(outputString);
            }
        }


        private static Commands ToCommand(string commandString)
        {
            Commands command;
           
            return Enum.TryParse(commandString, true, out Commands result) ? result : Commands.UNKNOWN;
        }

        private static bool Move(Commands _command)
        {
            bool _moveSuccess = false;

            switch(_command)
            {
                case Commands.NORTH:
                    if (location.row - 1 >= 0)
                    {
                        location.row -= 1;
                        _moveSuccess = true;
                    }
                    break;
                case Commands.SOUTH:
                    if (location.row - 1 < rooms.GetLength(0))
                    {
                        location.row += 1;
                        _moveSuccess = true;
                    }
                    break;
                case Commands.EAST:
                    if(location.column + 1 < rooms.GetLength(1))
                    {
                        location.column += 1;
                        _moveSuccess = true;
                    }
                    break;
                case Commands.WEST:
                    if (location.column - 1 >= 0)
                    {
                        location.column -= 1;
                        _moveSuccess = true;
                    }
                    break;
                default:
                    _moveSuccess = false;
                    break;
            }

            return _moveSuccess;
        }

        private static void InitializeRoomDescriptions()
        {
            

            rooms = new Room[,]
            {
                { 
                    new Room("Rocky Trail", "You are on a rock-strewn trail."), 
                    new Room("South of House", "You are facing the south side of a white house. There is no door here, and all the windows are barred."), 
                    new Room("Canyon View", "You are at the top of the Great Canyon on its south wall.")
                },
                { 
                    new Room("Forest", "This is a forest, with trees in all directions around you."), 
                    new Room("West of House", "This is an open field west of a white house, with a boarded ront door."), 
                    new Room("Behind House", "You are behind the white house.  In one corner of the house, there is a small window whihc is slightly ajar.")
                },
                { 
                    new Room("Dense Woods", "This is a dimly lit forest, with large trees all around.  To the east, there appears to be sunlight."), 
                    new Room("North of House", "You are facing the north side of a white house.  There is no door here, and all the windows are barred."), 
                    new Room("Clearing", "You are in a clearing, with a forest surrounding you on the west and south.")
                },
            };

            var roomMap = new Dictionary<string, Room>();

            foreach (Room room in rooms)
            {
                roomMap[room.name] = room;
            }

        }


    } //END Program class


    public class Room
    {

        public string name { get; }
        public string description { get; }

        public Room(string _name, string _description = null)
        {
            name = _name;
            description = _description;
        }
    }//End Room class



} //END namespace zork