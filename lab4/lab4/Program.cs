
namespace lab4
{
    #region strategy
    //сделаем штуку типо выбор оплаты карта сбп или наличка
    public interface Ipaymethod
    {
        void pay(int a);
    }

    public class card : Ipaymethod
    {
        public void pay(int a) => Console.WriteLine("оплата картой");
    }
    public class sbp : Ipaymethod
    {
        public void pay(int a) => Console.WriteLine("оплата сбп");
    }

    public class cash : Ipaymethod
    {
        public void pay(int a) => Console.WriteLine("оплата наличка");
    }

    public class payer
    {
        private Ipaymethod _paymethod;

        public void setmethod(Ipaymethod paymethod) => _paymethod = paymethod;

        public void setpay(int a)
        {
            _paymethod.pay(a);
        }

    }

    #endregion


    #region chainofresponsibility
    //это кол центр где решают проблемы

    public enum problemtype
    {
        easy,
        mid,
        hard
    }

    public class ticket
    {
        private readonly problemtype _type;
        public problemtype type => _type;

        public ticket(problemtype type) => _type = type;
    }

    public interface Isupport
    {
        void setnext(Isupport next);
        void handle(ticket t);
    }

    public class bot : Isupport
    {
        private Isupport _nextsupp;

        public void setnext(Isupport next) => _nextsupp = next;

        public void handle(ticket t)
        {
            if (t.type == problemtype.easy)
            {
                Console.WriteLine("бот решил проблему");
            }
            else if (_nextsupp != null)
            {
                _nextsupp.handle(t);
            }
        }
    }

    public class admin : Isupport
    {
        private Isupport _nextsupp;

        public void setnext(Isupport next) => _nextsupp = next;

        public void handle(ticket t)
        {
            if (t.type == problemtype.mid)
            {
                Console.WriteLine("оператор решил проблему");
            }
            else if (_nextsupp != null)
            {
                _nextsupp.handle(t);
            }
        }
    }

    public class proger : Isupport
    {
        private Isupport _nextsupp;

        public void setnext(Isupport next) => _nextsupp = next;

        public void handle(ticket t)
        {
            if (t.type == problemtype.hard)
            {
                Console.WriteLine("администратор решил проблему");
            }
            else if (_nextsupp != null)
            {
                _nextsupp.handle(t);
            }
        }
    }
    #endregion


    #region inerator
    //типо обход плейлиста

    public interface Iiterator<T>
    {
        bool hasnext();
        T next();
    }

    public class playlistiterator<T> : Iiterator<T>
    {
        private readonly List<T> _items;
        private int _position;

        public playlistiterator(List<T> items)
        {
            _items = items;
            _position = 0;
        }

        public bool hasnext() => _position < _items.Count;

        public T next()
        {
            if (hasnext())
            {
                return _items[_position++];
            }

            throw new IndexOutOfRangeException("конец плелиста");
        }
    }


    #endregion



    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("проверка стратегии");
            payer oplata = new payer();
            oplata.setmethod(new card());
            oplata.setpay(500);
            oplata.setmethod(new sbp());
            oplata.setpay(1200);
            oplata.setmethod(new cash());
            oplata.setpay(300);
            Console.WriteLine();


            Console.WriteLine("проверка цепочки");
            Isupport b = new bot();
            Isupport a = new admin();
            Isupport p = new proger();
            b.setnext(a);
            a.setnext(p);
            ticket t1 = new ticket(problemtype.easy);
            ticket t2 = new ticket(problemtype.mid);
            ticket t3 = new ticket(problemtype.hard);
            b.handle(t1);
            b.handle(t2);
            b.handle(t3);
            Console.WriteLine();


            Console.WriteLine("проверка итератора");
            List<string> tracks = new List<string> { "трек 1", "трек 2", "трек 3" };
            Iiterator<string> it = new playlistiterator<string>(tracks);
            while (it.hasnext())
            {
                Console.WriteLine(it.next());
            }
        }
    }
}