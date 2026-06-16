using System;

namespace RemotingSystem
{

    interface IRemote
    {
        void PowerOn();

        void ChangeChannel(int channelNumber);

        void IncreaseVolume();


    }

    interface IPrice
    {
        double GetPrice();
    }

    interface IRemoteManfacture : IRemote, IPrice
    {
        void GetManufactureDetals();
    }

    class SonyRemote : IRemote, IPrice
    {
        public double GetPrice()
        {
            return 1000.56;
        }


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

        public void TestMessage()
        {
            Console.WriteLine("Test message");
        }

    }

    class LGRemote : IRemote
    {
        public void ChangeChannel(int channelNumber)
        {
            Console.WriteLine($"LG TV changed to channel {channelNumber}.");
        }

        public void IncreaseVolume()
        {
            Console.WriteLine("LG TV volume increased.");
        }

        public void PowerOn()
        {
            Console.WriteLine("LG TV is now ON.");
        }
    }

    class SamsungRemote : IRemoteManfacture
    {
        public void ChangeChannel(int channelNumber)
        {
            Console.WriteLine($"Samsung TV changed to channel {channelNumber}.");
        }

        public void GetManufactureDetals()
        {
            Console.WriteLine("Manufacturer: Samsung Electronics");
            Console.WriteLine("Country: South Korea");
        }

        public double GetPrice()
        {
            return 999.99;
        }

        public void IncreaseVolume()
        {
            Console.WriteLine("Samsung TV volume increased.");
        }

        public void PowerOn()
        {
            Console.WriteLine("Samsung TV is now ON.");
        }
    }

    class Program
    {
        public static void Main()
        {
            //SonyRemote sonyRemote = new SonyRemote();

            //sonyRemote.TestMessage();

            IRemote sony_remote = new SonyRemote();
            sony_remote.PowerOn();
            sony_remote.ChangeChannel(1);
            sony_remote.IncreaseVolume();


            IPrice sony_remote_price = new SonyRemote();
            sony_remote_price.GetPrice();



            Console.WriteLine("-------------------------------------");

            IRemote lg_remote = new LGRemote();
            lg_remote.PowerOn();
            lg_remote.ChangeChannel(1);
            lg_remote.IncreaseVolume();


            IRemoteManfacture samsung_remoteManfacture = new SamsungRemote();
            samsung_remoteManfacture.ChangeChannel(1);

            IRemote samsung_remote = new SamsungRemote();
            samsung_remote.IncreaseVolume();

            IPrice samsun_remote_price = new SamsungRemote();
            samsun_remote_price.GetPrice();





        }
    }



}
