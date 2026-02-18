namespace Chapter6
{
    /*  [클래스]
     *  클래스는 객체 지향 프로그래밍의 기본 단위로, 데이터와 메서드를 하나로 묶는 틀이다.
     * 
    */
    internal class Program
    {
        static void Main(string[] args)
        {
            // Player 클래스의 인스턴스를 생성
            // 인스턴스 - 메모리를 할당하여 그 메모리를 올려두었다.
            Player player = new Player("Warrior", 100, 20);
            player.TakeDamage(50);
            player.Execute();
            player.Heal(30);
            player.SaveData();
            player.LoadDate();

            // Monster클래스의 인스턴스를 생성
            Monster slime = new Monster("Slime", 50, 10);
            slime.TakeDamage(10);
            slime.Execute();

            Monster gobline = new Monster("Goblin", 70, 15);
            gobline.TakeDamage(20);
            gobline.Execute();
        }
    }
    // 플레이어와 몬스터 클래스의 공통적인 부분을 합친클래스
    public class UnitBase
    {
        // 필드 - 내부에서 접근하기 위한 변수
        private int currentHp;
        /*
         * int score = 10;
         * int playerDamage = 25; // 카멜 케이스(camel case)
         * 
         */
        // 프로퍼티 - 외부에서 접근하기 위한 변수
        // 파스칼 케이스(Pascal Case)
        // get - 외부에서 접근할 때
        // set - 값을 쓸 때
        // 아래와 같이 한 줄로 할 수 있는 것은 자동구현 프러퍼티이다
        public string Name { get; set; }
        public int CurrentHp
        {
            get { return currentHp; }
            // 위를 아래처러 표현 가능하다.
            // get => currentHp;
            // 플레이어의 HP가 0보다 작게 나오는 것을 막기 위한 방법
            // 1. Max는 두 개의 값중에 큰 값을 선택하는 것이다.
            set { currentHp = Math.Max(value, 0); }

            // 2. Clamp 고정시키다
            // value값이 0 ~ MaxHP사이에 있으면 value값 리턴
            // 0보다 작으면 0 
            // MaxHp가 더 크면 MaxHp
            // set { currentHp = Math.Clamp(value, 0, MaxHp); }
        }
        public int MaxHp { get; set; }

        public int AttackPower { get; }

        public int Gold { get; set; }

        // 생성자 - 객체가 생성될 때 호출되는 메서드
        public UnitBase(String name, int maxHp, int attackPower, int gold = 1000)
        {
            // 프로퍼티 초기화
            Name = name;
            MaxHp = maxHp;
            CurrentHp = maxHp;  // 현재 HP는 최대 HP로 초기화
            AttackPower = attackPower;
            Gold = gold;

            // 특별한 로직 추가 기능
            //Console.WriteLine($"{Name}이 생성되었습니다.");

        }

        // 다형성(Polymorphism) - 같은 이름의 메서드가 다른 동작을 하도록 하는 것
        // 데미지 처리 (가상 메소드)
        // 가상메소드 - 자식 클래스에서 특별한 기능을 추가할 수 있도록 허용해준다
        public virtual void TakeDamage(int damage)
        {
            CurrentHp -= damage;
            Console.WriteLine($"{damage}만큼 피해를 입었습니다. 현재 HP: {CurrentHp}/{MaxHp}");

        }

        // 데이터 저장
        public virtual void SaveData()
        {
            try
            { 
            string saveData = $"{Name},{CurrentHp},{MaxHp},{Gold}";
            Console.WriteLine($"데이터 저장 : {saveData}");
            File.WriteAllText("gameSave.txt", saveData);
            }
            catch(Exception ex)
            {
                Console.WriteLine($"데이터 저장중에 오류가 발생했습니다. {ex.Message}");
            }
        }

        // 데이터 로드
        public virtual void LoadDate()
        {
            try
            {
                string data = File.ReadAllText("gameSave.txt");
                Console.WriteLine($"데이터 로드 완료: {data}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"파일 로드 중 오류가 발생했습니다.{ex.Message}");
            }
        }
    }

    // 플레이어 클래스
    // 플레이어는 UnitBase를 상속받는다.
    // Ctrl + . 하면 자동으로 생성자 만들어준다.
    public class Player : UnitBase, IAttackable, IHealable
    {
        // UnitBase에 있는 생성자를 실행해달라라는 의미
        public Player(string name, int maxHp, int attackPower) : base(name, maxHp, attackPower)
        {
            // 추가적인 작업 가능
            // Console.WriteLine($"플레이어 {Name}이 생성되었습니다.");
        }
        public override void TakeDamage(int damage)
        {
            base.TakeDamage(damage);

            if(CurrentHp <= 0)
            {
                Console.WriteLine($"{Name} 플레이어가 사망했습니다.");
            }
        }

        public void Execute()
        {
            Console.WriteLine($"{Name} 양손검 공격");
            // Effect
        }

        public void Heal(int amount)
        {
            CurrentHp += amount;
            Console.WriteLine($"{amount}만큼 회복했습니다. 현재 HP: {CurrentHp}/{MaxHp}");
        }
    }

    // 몬스터 클래스
    public class Monster : UnitBase, IAttackable
    {
        public Monster(string name, int maxHp, int attackPower) : base(name, maxHp, attackPower)
        {
        }

        public override void TakeDamage(int damage)
        {
            base.TakeDamage(damage);

            if (CurrentHp <= 0)
            {
                Console.WriteLine("아이템을 드랍했습니다.");
            }
        }

        public void Execute()
        {
            Console.WriteLine($"{Name} 일반 공격");

            // Animation,Sound,....
        }
    }

    // IAttackable 인터페이스 : Excute 메서드를 반드시 구현해야한다. 규칙(약속)을 정의
    public interface IAttackable
    {
        void Execute();
    }

    public interface IHealable
    {
        void Heal(int amount);
    }
}