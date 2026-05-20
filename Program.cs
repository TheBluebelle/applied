using System.Runtime.CompilerServices;

namespace applied
{
    public class TV :Device{
        private int channel;
        public int Channel { get { return channel; } set { channel = value; } }
        private int volumeLevel;
        public int VolumeLevel { get { return volumeLevel; } set { volumeLevel = value; } }
        private bool isOn;
        public bool IsOn { get { return IsOn; }set { isOn = value; } }
       public TV(int channel, int volume,bool ison ) {
            this.channel = channel;
            this.volumeLevel=volume;
            this.IsOn= ison;
        }
        public TV()
        {
            channel = 5;
            volumeLevel = 4;
            IsOn = true;
        }
         public TV(int channel, int volume)
        {
            this.channel = channel;
            this.volumeLevel = volume;
            IsOn =true;
        }
        public override void TurnOn() 
        {
            IsOn = true;
            Console.WriteLine("tv is now on");
        }
        public override void TurnOff()
        {
            IsOn = false;
            Console.WriteLine("tv is now off");
        }
        public void VolumeLevelUp(int num) 
        {
            if (num+this.volumeLevel > 8)
            {
                Console.WriteLine("ERROR: you must choose a number between 0 and 8");
            }
            else
            {
                this.volumeLevel = num + volumeLevel;
                Console.WriteLine("Volume is now {0}", this.volumeLevel);
            }
            
        }
        public override void GetStatus() 
        {
            Console.WriteLine(" tv name:" + this.volumeLevel);
            Console.WriteLine(" tv cahnnel:" + this.channel);
        }
        public void VolumeLevelUp()
        {
            if (this.volumeLevel == 8)
            {
                Console.WriteLine("ERROR:  highest volume");
            }
            else
            {
                this.volumeLevel++;
                Console.WriteLine("Volume is now {0}", this.volumeLevel);
            }

        }
        public void VolumeLevelDown(int num)
        {
            if ( this.volumeLevel-num < 0)
            {
                Console.WriteLine("ERROR: volume cant be lower than zero");
            }
            else
            {
                this.volumeLevel = volumeLevel-num;
                Console.WriteLine("Volume is now {0}", this.volumeLevel);
            }

        }
        public void VolumeLevelDown()
        {
            if (this.volumeLevel ==0 )
            {
                Console.WriteLine("ERROR:  lowest volume");
            }
            else
            {
                this.volumeLevel--;
                Console.WriteLine("Volume is now {0}", this.volumeLevel);
            }

        }
        public void ChannelUp(int ch) 
        {
            if (this.channel + ch >100)
            {
                Console.WriteLine("ERROR: channel cant be higher than 100");
            }
            else
            {
                this.channel = channel + ch;
                Console.WriteLine("youre now on channel {0}", this.channel);
            }
        }
        public void ChannelUp()
        {
            if (this.channel== 100)
            {
                Console.WriteLine("channel 101 does not exist");
            }
            else
            {
                this.channel ++;
                Console.WriteLine("youre now on channel {0}", this.channel);
            }
        }
        public void ChannelDown(int ch)
        {
            if (this.channel - ch <0)
            {
                Console.WriteLine("ERROR: channel cant be lower than 0");
            }
            else
            {
                this.channel = channel - ch;
                Console.WriteLine("youre now on channel {0}", this.channel);
            }

        }
        public void ChannelDown()
        {
            if (this.channel == 0)
            {
                Console.WriteLine(" channel 0 deosnt exist");
            }
            else
            {
                this.channel--;
                Console.WriteLine("youre now on channel {0}", this.channel);
            }
        }
        public void SetState(bool state) 
        {
        this.isOn=state;
        }
        public static TV operator ++(TV tv) 
        {
            if (tv.channel == 100)
            {
                Console.WriteLine("channel 101 does not exist");
                return tv;
            }
            else
            {
                tv.channel++;
                Console.WriteLine("youre now on channel {0}", tv.channel);
                return tv; //important
            }
        }
        public static TV operator --(TV tv)
        {
            if (tv.channel == 0)
            {
                Console.WriteLine("channel 0 does not exist");
                return tv;
            }
            else
            {
                tv.channel--;
                Console.WriteLine("youre now on channel {0}", tv.channel);
                return tv;
            }
        }
        public static TV operator +(TV tv, int num)
        {
            
            if (tv.volumeLevel + num < 0)
            {
                Console.WriteLine("ERROR: volume cant be lower than zero");
                return tv;
            }
            else
            {
                tv.volumeLevel = tv.volumeLevel + num;
                Console.WriteLine("Volume is now {0}", tv.volumeLevel);
                return tv;
            

            }
        }
        public static TV operator -(TV tv, int num)
        {

            if (tv.volumeLevel - num < 0)
            {
                Console.WriteLine("ERROR: volume cant be lower than zero");
                return tv;
            }
            else
            {
                tv.volumeLevel = tv.volumeLevel - num;
                Console.WriteLine("Volume is now {0}", tv.volumeLevel);
                return tv;


            }
        }
        private int[] Favs = new int[5];
        public int this[int index]
        {
            get { return Favs[index]; }
            set { Favs[index] = value; }
        }
    }
    public abstract class Device()
    {
        int volume;
        bool IsOn;
        public abstract void TurnOn();
        public abstract void TurnOff();
        public abstract void GetStatus();
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TV tv1 = new TV(5,4,true);
            tv1.GetStatus();

        }
    }
}
