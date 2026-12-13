using static System.Runtime.InteropServices.JavaScript.JSType;

namespace lab5
{
    #region proxy

    //у нас онлайн кинотеатр и мы проверяем есть ли подписька 

    public interface Ifilm
    {
        void watch(string name);
    }

    public class realfilf : Ifilm
    {
        public void watch(string name) => Console.WriteLine("фильм робит");
    }

    public class filmproxy : Ifilm
    {
        private readonly realfilf _realfilm;
        private readonly bool _haspodpis;

        public filmproxy (bool haspodpis)
        {
            _realfilm = new realfilf();
            _haspodpis = haspodpis;
        }

        public void watch (string name)
        {
            if (_haspodpis) _realfilm.watch(name);
            else Console.WriteLine("нини купи подпиську");
        }
    }

    #endregion


    #region adapter

    //допустим у нас есть градусник с фаренгейтами а нам надо цельсия

    public class us
    {
        public double getf() => 77;
    }

    public interface Itemp
    {
        double getc();
    }

    public class tempabapter : Itemp
    {
        private readonly us _us;

        public tempabapter(us us)
        {
            _us = us;
        }

        public double getc()
        {
            return (_us.getf() - 32) * 5 / 9;
        }
    }
    #endregion

    #region bridge 
    //допустим у нас есть разные классы и разные виды оружия

    public interface Iweapon
    {
        void hit(string style);
    }

    public class sword : Iweapon
    {
        public void hit(string style) => Console.WriteLine($"жесткий удар мечом {style}");
    }

    public class bow : Iweapon
    {
        public void hit(string style) => Console.WriteLine($"жесткий удар луком {style}");
    }

    public abstract class hero
    {
        protected Iweapon _weapon;

        public hero(Iweapon weapon)
        {
            _weapon = weapon;
        }

        public abstract void attack(string enemy);
    }

    public class warrior : hero
    {
        public warrior(Iweapon weapon) : base(weapon) { }

        public override void attack(string enenmy)
        {
            _weapon.hit($"в ярости по {enenmy}");
        }
    }

    public class rouge : hero
    {
        public rouge(Iweapon weapon) : base(weapon) { }

        public override void attack(string enenmy)
        {
            _weapon.hit($"из инвиза по {enenmy}");
        }
    }


    #endregion


    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("проверка прокси");
            Ifilm bedni = new filmproxy(false);
            Ifilm nebedni = new filmproxy(true);
            bedni.watch("шрек");
            nebedni.watch("шрек");
            Console.WriteLine();

            Console.WriteLine("проверка адаптера");
            us gradusnik = new us();
            Itemp temp = new tempabapter(gradusnik); 
            Console.WriteLine($"в цельсиях: {temp.getc()}");
            Console.WriteLine();


            Console.WriteLine("проверка моста");
            Iweapon mech = new sword();
            Iweapon luk = new bow();
            hero voin1 = new warrior(mech);
            hero voin2 = new warrior(luk);
            hero plut1 = new rouge(luk);
            hero plut2 = new rouge(mech);
            voin1.attack("гоблину");
            voin2.attack("гоблину");
            plut1.attack("гоблину");
            plut2.attack("гоблину");
        }
    }


}