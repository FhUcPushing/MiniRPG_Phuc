using System;
using System.Text;
using System.Collections.Generic;
namespace MiniRPG_Phuc
{
    class Entity
    {
        public string Ten;
        public int HP;
        public int ATK;

        public void TanCong(Entity dich)
        {
            dich.HP -= this.ATK;
        }
    }
    class Player : Entity
    {
        public int Gold;

        public Player(string ten, int hp, int atk, int gold)
        {
            Ten = ten;
            HP = hp;
            ATK = atk;
            Gold = gold;
        }

        public void HienThiThongTin()
        {
            Console.WriteLine($"[{Ten}], HP: {HP}, ATK: {ATK}, Gold: {Gold}");
        }

        public void LevelUp()
        {
            HP += 100;
            ATK += 10;
            Gold += 50;
        }
    }
    class Monster : Entity
    {
        public int goldQuai;

        public Monster(string tenQuai, int hpQuai, int atkQuai, int GoldQuai)
        {
            Ten = tenQuai;
            HP = hpQuai;
            ATK = atkQuai;
            goldQuai = GoldQuai;
        }
        public void HienThiThongTinQuai()
        {
            Console.WriteLine($"[{Ten}], HP: {HP}, ATK: {ATK}, Gold: {goldQuai}");
        }
    }
    class program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;  
            Console.WriteLine("Chào mừng bạn đến với minigame!");
            Console.Write("Hãy nhập tên nhân vật của bạn: ");
            string tenNV = Console.ReadLine();
            Player player = new Player(tenNV, 500, 80, 100);

            List<Monster> monsters = new List<Monster>();
            monsters.Add(new Monster("Bùa xanh", 800, 60, 500));
            monsters.Add(new Monster("Cóc thành tinh", 700, 50, 100));
            monsters.Add(new Monster("Sói", 650, 55, 90));

            while (true)
            {
                Console.WriteLine("Hãy lựa chọn!!!");
                Console.WriteLine("1. Xem thông tin nhân vật");
                Console.WriteLine("2. Đi săn quái");
                Console.WriteLine("3. Mở cửa hàng");
                Console.WriteLine("4. Thoát game");
                int chon = int.Parse(Console.ReadLine());
                switch (chon)
                {
                    case 1: player.HienThiThongTin(); break;
                    case 2: 
                        Random random = new Random();
                        int randomIndex = random.Next(monsters.Count);
                        Monster monster = monsters[randomIndex];
                        Monster monster1 = new Monster(monster.Ten, monster.HP, monster.ATK, monster.goldQuai);
                        Console.Write("Bạn sẽ combat với: ");
                        monster.HienThiThongTinQuai();

                        while(player.HP > 0 && monster.HP > 0)
                        {
                            player.TanCong(monster);
                            player.HP -= monster.ATK;
                        }
                        if(player.HP > 0)
                        {
                            Console.WriteLine("Bạn đã thắng quái");
                            player.Gold += monster.goldQuai;
                        }
                        else
                        {
                            Console.WriteLine("Game over!");
                        }
                        break;
                    case 3:
                        Console.WriteLine("Bạn có thể mua HP hoặc ATK tại đây bằng Gold!");
                        bool check = true;
                        while (check)
                        {
                            Console.WriteLine("Hãy chọn!!!");
                            Console.WriteLine("1. +100 HP với giá 50 Gold");
                            Console.WriteLine("2. +10 ATK với giá 30 Gold");
                            Console.WriteLine("3. Thoát cửa hàng");
     
                        int mua = int.Parse(Console.ReadLine());
                        switch (mua)
                        {
                            case 1:
                                if (player.Gold >= 50)
                                {
                                    player.HP += 100;
                                    player.Gold -= 50;
                                        Console.WriteLine("Mua HP thành công!");
                                }
                                else
                                {
                                    Console.WriteLine("Bạn không đủ tiền để mua HP");
                                }
                                break;
                            case 2:
                                if (player.Gold >= 30)
                                {
                                    player.ATK += 10;
                                    player.Gold -= 30;
                                        Console.WriteLine("Mua ATK thành công!");
                                    }
                                else
                                {
                                    Console.WriteLine("Bạn không đủ tiền để mua ATK");
                                }
                                break;
                            case 3:
                                    check = false;
                                break;
                        }
                        }
                        break;
                    case 4:
                        Environment.Exit(0);
                        break;
                }
            }
        }
    }
}

