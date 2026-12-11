using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.MultipleIOImplementaion
{
    internal class SmartPhone : IPhone , IMediaPlayer , ICamera
    {
        public string Model { get; set; }
        public SmartPhone(string model)
        {
            Model = model;
        }
        public void Call(string number) => Console.WriteLine($"Calling Number : {number}");

        public void PlayMusic(string file) => Console.WriteLine($"Playing Music {file}");

        public void PlayVideo(string file) => Console.WriteLine($"Playing Video {file}");

        public void RecordVideo() => Console.WriteLine("Record Video...");

        public void SendSMS(string message) => Console.WriteLine($"SMS Message : {message}");

        public void TakePhoto() => Console.WriteLine("Taking Picture...");
    }
}
