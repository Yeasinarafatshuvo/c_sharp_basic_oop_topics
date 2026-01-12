using System;

namespace CSharpBasicOOP.Topics
{
    // ==========================================
    // Topic: Interfaces
    // ==========================================

    /*
     * EXPLANATION:
     * 
     * 1. Interface: A contract. It only defines 'what' can be done, not 'how'.
     *    - Can contain methods, properties, events, indexers.
     *    - Cannot have fields.
     *    - Supports Multiple Inheritance (Class can implement multiple interfaces).
     *    
     * 2. Default Implementation (C# 8.0+):
     *    - Interfaces CAN now have method bodies (optional to override).
     *    
     * 3. Explicit Implementation:
     *    - Used when two interfaces have methods with the same name.
     *    - Or to hide the interface member unless cast to that interface.
     *    
     * 4. Extending Interface:
     *    - An interface can inherit from another interface.
     */

    public static class InterfacesExample
    {
        public static void Run()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("       Runing: Interfaces Example         ");
            Console.WriteLine("------------------------------------------");

            Console.WriteLine("-- Basic Implementation --");
            FileLogger fl = new FileLogger();
            fl.Log("File saved.");

            Console.WriteLine("\n-- Default Implementation --");
            // Must cast to Interface to use Default Implementation IF not overridden
            ILogger defLogger = new ConsoleLogger();
            defLogger.Log("Console log.");
            defLogger.LogError("Error msg using default implementation.");

            Console.WriteLine("\n-- Explicit Implementation --");
            SmartPhone phone = new SmartPhone();
            // phone.TakePhoto(); // Error: Not accessible directly
            ICamera camera = phone;
            camera.TakePhoto(); // "Snap!"

            IGps gps = phone;
            gps.Locate(); // "GPS Coordinates..."

            // Conflict Resolution
            IMusicPlayer player = phone;
            player.Play(); 
            IVideoPlayer video = phone;
            video.Play(); 

            Console.WriteLine("\n-- Extended Interface --");
            AdvancedUser user = new AdvancedUser();
            user.Connect();
            user.Transfer();
        }
    }

    // 1. Basic Interface
    public interface ILogger
    {
        void Log(string message);

        // 2. Default Implementation
        void LogError(string error)
        {
            Console.WriteLine($"[Default Error]: {error}");
        }
    }

    public class FileLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"Writing to file: {message}");
        }
        // LogError is optional to implement because it has default body
    }

    public class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"Writing to console: {message}");
        }
    }

    // 3. Explicit Implementation & Multiple Inheritance
    public interface ICamera { void TakePhoto(); }
    public interface IGps { void Locate(); }
    public interface IMusicPlayer { void Play(); }
    public interface IVideoPlayer { void Play(); }

    public class SmartPhone : ICamera, IGps, IMusicPlayer, IVideoPlayer
    {
        // Explicit: Can only be called via ICamera
        void ICamera.TakePhoto()
        {
            Console.WriteLine("Camera: Snap!");
        }

        // Implicit (Normal): Can be called via IGps OR class instance (if public)
        // But here we make it Explicit for demo
        void IGps.Locate()
        {
            Console.WriteLine("GPS: 40.71, -74.00");
        }

        // Resolving Name Conflict (Play)
        void IMusicPlayer.Play()
        {
            Console.WriteLine("Music: Playing Song...");
        }

        void IVideoPlayer.Play()
        {
            Console.WriteLine("Video: Playing Movie...");
        }
    }

    // 4. Extending Interface
    public interface IConnection
    {
        void Connect();
    }

    public interface IFtpConnection : IConnection // Inheritance
    {
        void Transfer();
    }

    public class AdvancedUser : IFtpConnection
    {
        public void Connect()
        {
            Console.WriteLine("Connected.");
        }

        public void Transfer()
        {
            Console.WriteLine("Transferring data...");
        }
    }
}
