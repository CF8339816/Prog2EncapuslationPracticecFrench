using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prog2EncapuslationPracticecFrench
{
   class Program
    {



        static void Main()
        {

            Enemy enemy = new Enemy(health: 105, xPos: 2, yPos: 17); //easier to read cna rt click and rename to cascade rename all vars of that type
         /*  //enemy.health = 100;   //first exaMPLE
           * //enemy.x = 5;
        *    //enemy.y = 10;
            */
            Enemy enemy2 = new Enemy(99, 3, 7);// works but is more obscure 
            /*  //enemy2.health = 50;   //first exaMPLE
             * //enemy2.x = 7;
             * //enemy2.y = 10;
            */

            /*
           // Console.WriteLine($"Enemy1: HP: {enemy.health}, Enemy1: x: {enemy.x}, Enemy1: y: {enemy.y} \n Enemy2: HP: {enemy2.health}, Enemy2: x: {enemy2.x}, Enemy2: y: {enemy2.y}");    //first exaMPLE
            */
           
            
            
            Console.WriteLine($"Enemy1: HP: {enemy.GetHealth()}, Enemy1: x: {enemy.GetX()}, Enemy1: y: {enemy.GetY()} \n Enemy2: HP: {enemy2.GetHealth()}, Enemy2: x: {enemy2.GetX()}, Enemy2: y: {enemy2.GetY()}");
            
            
            
            // StatModifier[] mods;




        }




    }

    class Enemy
    {
        int _health;
        int _x;
        int _y;

        public int GetHealth()
        {
            return _health;
        }
        public int GetX()
        {
            return _x;
        }
        public int GetY()
        {
            return _y;
        }
        public Enemy(int health, int xPos, int yPos)
        {
            _health = health;
            _x = xPos;
            _y = yPos;

            
        }
        /*
       * //public int health;   //first exaMPLE
        * //public int x;
        * //public int y;
        */


    }

    //class StatModifier
    //{ 
    
    //}

}
