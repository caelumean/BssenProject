namespace Chapter4
{
    /*  반복문
     * -for문, foreach문, while문, do-while문
     * 
     * 
     * 
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            int playerHp = 30;
            int monsterHp = 20;
            bool isGameOver = false;

            // 게임 루프
            // !(true) => false , !(false) => true
            while(!isGameOver) // 조건식 == true;
            {
                // 게임 로직

                // 몬스터와 플레이어의 HP출력
                DisplayHpStatue(playerHp, monsterHp);

                // 턴제 랜덤 공격
                // 플레이어 공격
                int playerDamage = RandomDamage(5, 10);
                monsterHp -= playerDamage;

                Console.WriteLine($"플레이어 공격 : {playerDamage} 데미지! => 몬스터 HP : {monsterHp}");
                
                // 몬스터 사망 체크
                if((monsterHp <= 0) || (playerHp <= 0))
                {
                    isGameOver = true;
                }

                // 몬스터 공격
                int monsterDamage = RandomDamage(3, 8);
                playerHp -= monsterDamage;
                Console.WriteLine($"몬스터 공격 : {monsterDamage} 데미지! => 플레이어 HP : {playerHp}");
                
            }
            Console.WriteLine("게임 종료");

            // 삼항 연산자
            // 조건식 ? 참일때 실행할 코드 : 거짓일때 실행할 코드
            string result = (playerHp > 0) ? "플레이어 승리!" : "몬스터 승리";
            int gainGold = (monsterHp < 0) ? 100 : 0;

            Console.WriteLine($"{result} \n획득 골드: {gainGold}");

        }
        private static void DisplayHpStatue(int playerHp, int monsterHp)
        {
            Console.WriteLine($"Player HP : {playerHp}, Monster HP : {monsterHp}");
        }

        private static int RandomDamage(int min, int max)
        {
            int value = new Random().Next(min, max);

            return value;
            // return new Random().Next(min, max);
        }
    }
}
