namespace Chapter1
{
    /* 변수 & 자료형
     * -변수 : 데이터를 저장하는 공간
     * - 숫자형 : int, float ( double, decimal, long, short, byte)
     * - 문자형 : char, string
     * - 논리형 : bool (true, false)
     * - 컬렉션 : 배열, 리스트, 딕셔너리 등
     *
     * */
    internal class Program
    {
        static void Main(string[] args)
        {
            // 변수 선언 : 데이터형 변수명;
            string playerName = "Hero"; // = 대입 연산자 : a = b (b를 a에 대입)
            int playerLevel = 1;

            // 실수형(flaot) 뒤에 f를 붙여야함
            float currentHp = 100.0f;
            float maxHp = 100.0f;

            // 치명타 확률 25%
            double criticalRate = 0.25;

            // 논리형 변수 선언 : true(참), false(거짓)
            bool isAlive = true;

            // 출력
            Console.WriteLine("플레이어 이름 : " + playerName);   // 문자열 + 문자열
            // Console.WriteLine("플레이어 레벨 : " + playerLevel);  // 문자열 + 숫자형(자동 형변환)
            Console.WriteLine($"플레이어 레벨: {playerLevel:D3}"); // D3 : 3자리 숫자 형식(001, 002,....)
            // Console.WriteLine("Current HP : " + currentHp + " / " + maxHp);
            // 문자열 보간법 (C# 6.0 이상)
            Console.WriteLine($"현재 HP : {currentHp} / {maxHp}");
            Console.WriteLine($"크리티컬 확률 : {criticalRate:P0}");  // P0:백분율 형식


        }
    }
}
