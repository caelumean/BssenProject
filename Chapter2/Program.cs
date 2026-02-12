namespace Chapter2
{
    /* 연산자 & 조건식
     * 산술 연산자 : +, -, *, /, %
     * 대입 연산자 : = , +=, -=, *=, /=, %=
     * 비교 연산자 : ==, !=, >, <, >=, <=
     * 논리 연산자 : &&(AND), || (OR), !(NOT)
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            // HP 관련 변수
            int currentHp = 100;
            int maxHp = 100;

            // 데미지 변수
            int heal = 10;
            int damage = 30;

            // 크리티컬 데미지 증폭율
            float criticalModifier = 0.25f; // 25%
            //크리티컬 히트 여부
            bool isCritical = true;

            Console.WriteLine($"현재 HP : {currentHp} / {maxHp}");

            currentHp -= damage;    // currentHp = currentHp - damage;
            Console.WriteLine($"현재 HP : {currentHp} / {maxHp}");

            currentHp += heal;  // currentHp = currentHp + heal;
            Console.WriteLine($"현재 HP : {currentHp} / {maxHp}");

            isCritical = false;

            // 치명타 계산
            if(isCritical)
            {
                // (기본데미지 * 치명타 증폭율)
                int totalDamage = damage + (int)(damage * criticalModifier);
                currentHp -= totalDamage;
                Console.WriteLine($"치명타 데미지 : {totalDamage}, 현재 HP : {currentHp} / {maxHp}");
            }
            else
            {
                currentHp -= damage;
                Console.WriteLine("일반 공격");
                Console.WriteLine($"현재 HP : {currentHp} / {maxHp}");

            }

        }
    }
}
