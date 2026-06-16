using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotingSystem_1
{
    interface IRemote
    {
        void PowerOn();
        void ChangeChannel(int channelNumber);
        void IncreaseVolume();

    }

    class SonyRemote : IRemote
    {
        public void PowerOn()
        {
            Console.WriteLine("Sony TV is now ON.");
        }

        public void ChangeChannel(int channelNumber)
        {
            Console.WriteLine($"Sony TV changed to channel {channelNumber}.");
        }

        public void IncreaseVolume()
        {
            Console.WriteLine("Sony TV volume increased.");
        }
    }

    class LGRemote : IRemote
    {
        public void PowerOn()
        {
            Console.WriteLine("LG TV is now ON.");
        }

        public void ChangeChannel(int channelNumber)
        {
            Console.WriteLine($"LG TV changed to channel {channelNumber}.");
        }

        public void IncreaseVolume()
        {
            Console.WriteLine("LG TV volume increased.");
        }
    }


    class Program
    {
        static void Main()
        {
            IRemote lg_remote = new LGRemote();
            lg_remote.PowerOn();
            lg_remote.ChangeChannel(1);
            lg_remote.IncreaseVolume();



            IRemote sony_remote = new SonyRemote();
            sony_remote.PowerOn();
            sony_remote.ChangeChannel(2);
            sony_remote.IncreaseVolume();
        }
    }



}
