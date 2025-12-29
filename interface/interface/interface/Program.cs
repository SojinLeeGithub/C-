using InterfaceBasic;

class Program

{
  static void Main(string[] args)
    {
        //File.WriteAllText("C:\\sojin\\c#\\test.txt", "문자열을 파일에 씁니다.");
        //Console.WriteLine(File.ReadAllText("C:\\sojin\\c#\\test.txt"));
   
        using (StreamReader reader = new StreamReader("C:\\sojin\\c#\\test.txt"))
        {

            string line;
            while ((line = reader.ReadLine()) != null)
                if(line != "반복 : 2")
                {
                    Console.WriteLine(line);
                }

        
            


        }
        
    }
}