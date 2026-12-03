using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Days

{
    public class Day2
    {
        String input = "bgoorobbooorrborgovoroggvvgvrrorbgrrrrrbgbbgovbgrrgrrrrovgbrrorrgbrrbvbogvrorggbbbvbogrggvrogbbgrrvrgbggrbbvrbggbbrbgrvrvbbrbrrvvrbbbrvbrvgrgrrvgbgggrvgorrvorgrorgobgrrbrvbgvvobgorrrbrggbgogvrrbgrogvgvbbrorggrbogbvvrrrvvrbbrgrbrgobvgroggoorvororvbgbgbbobgvbrgbrrvovrrogvvrgrgrborvbrvbgrbggvobrbggvgvvrvgrrrvgvrrrgvgvrggrobvbrororvvbgbbbrrgrrrbgrrrborobrvbrrovrbrgrrborbggvvrrbvrorgobggorgrrvrgvvgoggbggbgobbvrrrbvggvrboborbgoooovbobrrrorgbovogogvvrrvvvrbbgvvvgvrvvgogbggrvrrooovoogvggrvorrbvrvgrrrgbrggrrrrbgovbgvrvvgbbrorbbrbgrggvgrvbvvbrbvrbbrgrgbrbrvvgovvbvvgbgrbrggvrrvrborvgrgggrbgvgvbboborgrogvrvrgooovbovrgvggvrrbbborbrvgbbvbrrbbrbgrbrvbgorgbbovggoggbrovgvbrvvvggrrbbrbrgvgvvobrbgrgrrgbvboorbbobbrvvvrrgrrrrogvvrvvvrvobbogrvboorbrbggvovbbbobbbrrgvvrvbobgorrrorrvrovbggroorrgbrbggggvrbrgvorrogvrbrrrvrvgbvvovgvgrgvrgvrrboobrggvgvroovrobvgbbgrgggrrrbrvrovvbgrgvogvvggvvrrvorvvgrgbvogrgrrvgbrvrrgorgorobrrgbvrgvvvrgvrvvrrrvoobo";

        public String showInput() { return input; }

        public string runSolutionOne()
        {
            char[] characters = input.ToCharArray();
            char currentSpot;
            char nextSpot;
            long currentSpotIndex;
            long nextSpotIndex;
            long steps = 0;
            long stepsToEdge;
            //red (r), orange (o), yellow (y), green (g), blue (b), and violet (v)
            List<char> colors = new List<char>() { 'r', 'o', 'y', 'g', 'b', 'v' };

            for (int i = 0; i < characters.Length - 1; i++)
            {
                currentSpot = characters[i];
                nextSpot = characters[i+1];
                currentSpotIndex = colors.IndexOf(currentSpot);
                nextSpotIndex = colors.IndexOf(nextSpot);
                if (currentSpotIndex == nextSpotIndex)
                {
                    steps += 6;
                }
                if (nextSpotIndex < currentSpotIndex)
                {
                    stepsToEdge = 6 - currentSpotIndex;
                    steps += nextSpotIndex + stepsToEdge;
                }
                if (nextSpotIndex > currentSpotIndex)
                {
                    steps += nextSpotIndex - currentSpotIndex;
                }
            }
            return steps.ToString();
        }

        public string runSolutionTwo()                
        {
            var listchars = input.ToCharArray().ToList();
            //red (r), orange (o), yellow (y), green (g), blue (b), and violet (v)
            var allTheRs = (from r in listchars where r == 'r' select r).ToList();
            var allTheVs = (from v in listchars where v == 'v' select v).ToList();
            var allTheBs = (from b in listchars where b == 'b' select b).ToList();
            var allTheGs = (from g in listchars where g == 'g' select g).ToList();
            var allTheYs = (from y in listchars where y == 'y' select y).ToList();
            var allTheOs = (from o in listchars where o == 'o' select o).ToList();
            listchars.Clear();
            listchars.AddRange(allTheRs);
            listchars.AddRange(allTheVs);
            listchars.AddRange(allTheBs);
            listchars.AddRange(allTheGs);
            listchars.AddRange(allTheYs);
            listchars.AddRange(allTheOs);
            var newInput = new string(listchars.ToArray());
            char[] characters = newInput.ToCharArray();

            
            char currentSpot;
            char nextSpot;
            long currentSpotIndex;
            long nextSpotIndex;
            long steps = 0;
            long stepsToEdge;
            //red (r), orange (o), yellow (y), green (g), blue (b), and violet (v)
            List<char> colors = new List<char>() { 'r', 'o', 'y', 'g', 'b', 'v' };

            for (int i = 0; i < characters.Length - 1; i++)
            {
                currentSpot = characters[i];
                nextSpot = characters[i + 1];
                currentSpotIndex = colors.IndexOf(currentSpot);
                nextSpotIndex = colors.IndexOf(nextSpot);
                if (currentSpotIndex == nextSpotIndex)
                {
                    steps += 6;
                }
                if (nextSpotIndex < currentSpotIndex)
                {
                    stepsToEdge = 6 - currentSpotIndex;
                    steps += nextSpotIndex + stepsToEdge;
                }
                if (nextSpotIndex > currentSpotIndex)
                {
                    steps += nextSpotIndex - currentSpotIndex;
                }
            }
            steps += 6;
            return steps.ToString();
        }

        private char[] reArrangeInput(string characters) {

            var listchars = characters.ToCharArray().ToList();
            //red (r), orange (o), yellow (y), green (g), blue (b), and violet (v)
            var allTheRs = (from r in listchars where r == 'r' select r).ToList();
            var allTheVs = (from v in listchars where v == 'v' select v).ToList();
            var allTheBs = (from b in listchars where b == 'b' select b).ToList();
            var allTheGs = (from g in listchars where g == 'g' select g).ToList();
            var allTheYs = (from y in listchars where y == 'y' select y).ToList();
            var allTheOs = (from o in listchars where o == 'o' select o).ToList();
            listchars.Clear();
            listchars.AddRange(allTheRs);
            listchars.AddRange(allTheVs);
            listchars.AddRange(allTheBs);
            listchars.AddRange(allTheGs);
            listchars.AddRange(allTheYs);
            listchars.AddRange(allTheOs);
            return listchars.ToString().ToCharArray();



        }


        
    }
}
