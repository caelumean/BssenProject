namespace Chapter5
{
    /* 배열과 컬렉션
     * - 배열 : 동일한 데이터 형의 집합체
     * - 기본 문법
     *  데이터타입[] 배열이름 = new 데이터타입[크기]     // 선언 및 생성
     *  데이터타입[] 배열이름 = {값1, 값2, 값3, ...}    // 선언, 생성, 초기화
     *  
     *  주요 컬렉션
     *  T: 어떠한 타입이든 다 들어간다는 뜻
     *  List<T> : 동적배열(제너릭)
     *  List<string> names = new List<string>();
     *  List<int> scores = enw List<int>();
     *  
     *  
     *  Dictionary<Tkey, TValue> :  키-값 쌍 저장(제너릭)
     *  HashSet<T> : 중복없는 집합(제너릭)
    */
    internal class Program
    {
        static void Main(string[] args)
        {
            // 배열 선언과 초기화
            // 아이템 드랍 배열
            //string[] droopItems = new string[10];
            //droopItems[0] = "Potion";
            //droopItems[1] = "Sword";
            //droopItems[2] = "Shield";

            string[] droopItems = {"Potion", "Sword", "Shield", "Helmet", "Aromor"
                    ,"Boots", "Ring", "Amulet", "Bow", "Arrow"};

            // 출력 for문
            //i++ => i =  i+1 / ++i => i= i+1
            DisplayDropItems(droopItems);

            // 인벤토리 (가변적이 크기)
            List<string> inventory = new List<string>();

            // 아이템 추가
            inventory.Add("potion");
            inventory.Add("Sword");
            inventory.Add("Shield");
            inventory.Add("Helmet");

            DisplayInventory(inventory);

            // 아이템 제거
            inventory.Remove("Helmet");

            DisplayInventory(inventory);
        }
       private static void DisplayInventory(List<string> inventory)
       {
            Console.WriteLine("=== 인벤토리 ===");
            for(int i=0; i<inventory.Count; i++)
            {
                Console.WriteLine($"[{i}] {inventory[i]}");
            }
       }
         

        private static void DisplayDropItems(string[] droopItems)
        {
            for (int i = 0; i < droopItems.Length; i++)
            {
                Console.WriteLine($"[{i}]   {droopItems[i]}");
            }
        }
    }
}
