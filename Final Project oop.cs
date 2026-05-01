using System;

namespace LibrarySystem
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public User(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public void DisplayUser()
        {
            Console.WriteLine("User ID: " + Id);
            Console.WriteLine("Name: " + Name);
        }
    }
}