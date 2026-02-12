namespace Chapter3
{
    /* 메서드 Method (함수 Function)
      기본 구조
      매개변수 = 파라미터
      private, public, protected, internal
      접근 제한자 반환형 메서드이름 (매개변수1,매개변수2, ...)
      {
          실행할 코드;
          return 반환값; // 반환형이 void가 아닌 경우
      }
     
     접근 제한자 void 메서드이름(매개변수1, 매개변수2, ...)
     {
      실행할 코드;
     }
     접근 제한자 void 매서드이름()
     {
      실행할 코드;
     }
     int Add(int a,int b)
     {
      int sum = a + b;
      return sum;
     }
    int result = Add(3, 5); // resule 8
    Console.WriteLine(result);
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            // 반환값이 없는 메서드
            ShowPlayerStatus();

            // 반환값이 없는 매개변수(파라미터)가 있는 메서드
            TakeDamage(30);

            // 반환값이 있는 메서드
            int playerAttackPower = 10;
            int damge = CalAttackDamage(playerAttackPower);

            Console.WriteLine($"최종 데미지 : {damge}");

            TakeDamage(CalAttackDamage(playerAttackPower));
        }

        private static void TakeDamage(int damage)
        {
            Console.WriteLine($"플레이어가 {damage}의 피해를 입었습니다.");
        }

        private static void ShowPlayerStatus()
        {
            Console.WriteLine("플레이어의 상태를 출력");
        }

        private static int CalAttackDamage(int attackPower)
        {
            int totalDamage = attackPower * 2;

            return totalDamage;
        }
    }
}
