using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.MultipleIOImplementaion
{
    internal interface IMediaPlayer
    {
        void PlayMusic(string file);
        void PlayVideo(string file);
    }
}
