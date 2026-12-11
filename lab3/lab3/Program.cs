using System;
using System.Security.AccessControl;
using System.Threading.Channels;

namespace lab3
{
    #region  singleton
    public class gamesettings
    {
        private static gamesettings _instance;
        private int _volume;

        public int volume
        {
            get => _volume;
            set => _volume = value;
        }

        private gamesettings() {
            _volume = 100;
        }

        public static gamesettings getinstance()
        {
            if (_instance == null)
            {
                _instance = new gamesettings();
            }

            return _instance;
        }
    }
    #endregion

    #region factorymethod

    //допустим нам надо сначала в тг выслать сообщение потом на почту потом на телефон
    public interface Inotif
    {
        void send(string mess);
    }

    public class telegrammnotif : Inotif
    {
        public void send(string mess)
        {
            Console.WriteLine(mess);
        }
    }

    public class emailmnotif : Inotif
    {
        public void send(string mess)
        {
            Console.WriteLine(mess);
        }
    }

    public class numbermnotif : Inotif
    {
        public void send(string mess)
        {
            Console.WriteLine(mess);
        }
    }
    public abstract class notifcenter
    {
        public abstract Inotif createnotif();

        public void message(string mes)
        {
            Inotif notif = createnotif();
            notif.send(mes);
        }
    }

    public class telegrammsender : notifcenter
    {
        public override Inotif createnotif() => new telegrammnotif();
    }

    public class emailmsender : notifcenter
    {
        public override Inotif createnotif() => new emailmnotif();
    }

    public class numbermsender : notifcenter
    {
        public override Inotif createnotif() => new numbermnotif();
    }


    #endregion

    #region abstractfactory

    //допустим мы в игрульке и у нас есть две локации лес и вулкан, в лесу у нас спавняться только волки и травки, а на вулкане у нас дракон и камень драгоценный

    public interface Ienemy
    {
        void attack();
    }

    public interface Iloot
    {
        void spawn();
    }

    public class forestenemy : Ienemy
    {
        public void attack() => Console.WriteLine("волчок атакует!");
    }

    public class volcanoenemy : Ienemy
    {
        public void attack() => Console.WriteLine("дракон рычит");
    }

    public class forestloot : Iloot
    {
        public void spawn() => Console.WriteLine("заспавнилась травка");
    }

    public class volcanoloot : Iloot
    {
        public void spawn() => Console.WriteLine("заспавнился камень крутой");
    }

    public interface Ibiomefactory
    {
        Ienemy createenemy();
        Iloot createloot();
    }

    public class forestfactory : Ibiomefactory
    {
        public Ienemy createenemy() => new forestenemy();
        public Iloot createloot() => new forestloot();
    }
    public class volcanofactory : Ibiomefactory
    {
        public Ienemy createenemy() => new volcanoenemy();
        public Iloot createloot() => new volcanoloot();
    }

    public class gamelevel
    {
        private readonly Iloot _loot;
        private readonly Ienemy _enemy;

        public gamelevel(Ibiomefactory factory)
        {
            _loot = factory.createloot();
            _enemy = factory.createenemy();
        }

        public void attack()
        {
            _enemy.attack();
        }

        public void spawn()
        {
            _loot.spawn();
        }
    }


    #endregion

    #region builder
    //собираем компек
    public class pc
    {
        private string _proc = string.Empty;
        private string _videocarta = string.Empty;
        private string _oper = string.Empty;

        public string proc
        {
            get => _proc;
            set => _proc = value;
        }
        public string videocarta
        {
            get => _videocarta;
            set => _videocarta = value;
        }
        public string oper
        {
            get => _oper;
            set => _oper = value;
        }

        public override string ToString() =>
            $"пк:\n" +
            $" проц: {_proc}\n" +
            $" видекорта: {_videocarta}\n" +
            $" опер: {_oper}";

    }

    public interface Ipcbuilder
    {
        void buildproc();
        void buildvideocarta();
        void buildoper();
        pc getresult();
    }

    public class coolpcbuilder : Ipcbuilder
    {
        private readonly pc _pc;

        public coolpcbuilder()
        {
            _pc = new pc();
        }

        public void buildproc() => _pc.proc = "i19";
        public void buildvideocarta() => _pc.videocarta = "nvidiya 11030";
        public void buildoper() => _pc.oper = "ddr15 128gb";
        public pc getresult() => _pc;
    }

    public class pcboss
    {
        private readonly Ipcbuilder _pcbuilder;
        
        public pcboss(Ipcbuilder pcbuilder)
        {
            _pcbuilder = pcbuilder;
        }

        public void consractpc()
        {
            _pcbuilder.buildoper();
            _pcbuilder.buildproc();
            _pcbuilder.buildvideocarta();
        }
    }


    #endregion
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("проверка сингтона мы проверяем что даже если мы перезапишем только один экземпляр то все равно поменяются все и у нас выведет 25 и true");
            gamesettings set1 = gamesettings.getinstance();
            gamesettings set2 = gamesettings.getinstance();
            set1.volume = 25;
            Console.WriteLine(set2.volume);
            Console.WriteLine(object.ReferenceEquals(set1, set2));
            Console.WriteLine();

            Console.WriteLine("проверяем работу факториметод");
            notifcenter telega = new telegrammsender();
            telega.message("смска");
            notifcenter email = new emailmsender();
            email.message("ммска");
            notifcenter number = new numbermsender();
            number.message("пепе");
            Console.WriteLine();


            Console.WriteLine("проверяем абстрактфабрик");
            gamelevel forest = new gamelevel(new forestfactory());
            forest.attack();
            forest.spawn();
            gamelevel volcano = new gamelevel(new volcanofactory());
            volcano.attack();
            volcano.spawn();
            Console.WriteLine();


            Console.WriteLine("проверка билдера");
            Ipcbuilder builder = new coolpcbuilder();
            pcboss boss = new pcboss(builder);
            boss.consractpc();
            pc mypc = builder.getresult();
            Console.WriteLine(mypc);
        }
    }


}