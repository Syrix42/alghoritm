using System.Runtime.ExceptionServices;
using System.Threading.Tasks;

public class Program
{

    public static void Main()
    {
        List<ZojMoratab> zojha = new List<ZojMoratab>();
        List<ZojMoratab> ResultList = new List<ZojMoratab>();
        zojha.Add(new ZojMoratab(1, 5));
        zojha.Add(new ZojMoratab(4, 9));
        zojha.Add(new ZojMoratab(7, 12));
        zojha.Add(new ZojMoratab(10, 24));
        int LastFirstValue = 0;
        int LastSecondValue = 0;
        for (int i = 0; i < zojha.Count; i++)

        {
            if (i == 0)
            {
                LastFirstValue = zojha[i].firstvalue;
                LastSecondValue = zojha[i].secondvalue;
                continue;
            }



            if (LastSecondValue > zojha[i].firstvalue)
            {
                ResultList.Add(new ZojMoratab(LastFirstValue, zojha[i].secondvalue));
                LastFirstValue = zojha[i].firstvalue;
                LastSecondValue = zojha[i].secondvalue;

            }
            else
            {
                LastFirstValue = zojha[i].firstvalue;
                LastSecondValue = zojha[i].secondvalue;
                if (i < zojha.Count && LastSecondValue > zojha[i + 1].firstvalue)
                {
                    continue;
                }
                else
                {
                    ResultList.Add(new ZojMoratab(zojha[i].firstvalue, zojha[i].secondvalue));
                }

            }


        }
        foreach (var item in ResultList)
        {
            Console.WriteLine($"({item.firstvalue} , {item.secondvalue})");
        }

    }


}


public class ZojMoratab
{
    public int firstvalue;
    public int secondvalue;

    public ZojMoratab(int FirstValue, int SecondValue)
    {
        firstvalue = FirstValue;
        secondvalue = SecondValue;
    }
}