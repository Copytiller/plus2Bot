using System;
using System.IO;
using System.Globalization;
using System.Text;

public class CPHInline
{
	public bool Execute()
	{
   
        bool stackingReward=false; //can give multiple +2's -2's per message total
//CPH.SendMessage("What is your green", true, true);
        float num_reward=0;
        float num_subtraction;
        int stretch_hypo=0;
         //

         DateTime localDate = DateTime.Now;
    string date = Convert.ToString(localDate);
    string dateNew ="";
    for(int i4=0; i4<10; i4++){
    if (date[i4] == Convert.ToChar("/")){dateNew+=Convert.ToString("_");}else{dateNew+=date[i4];}}
    string dateFinal;

        //string dateFinal = Convert.ToString(dateChar);
        //write to file
          string filename = "+2Log_" + dateNew;
          string filenamefull = filename + ".txt";
          string path = @"C:\Users\Eop\Desktop\+2\" + filenamefull;
        // This text is added only once to the file.
        if (!File.Exists(path))
        {
            // Create a file to write to.
            using (StreamWriter sw = File.CreateText(path))
            {
                sw.WriteLine(localDate);
                sw.WriteLine("-------------------------");
            }	
        }
        //


        //dummy msg
        //"This is a +2342.42.4  +0.25  -4 -4 -4 -4   -3 +54.4123.42 message"
                CPH.TryGetArg("user", out string username);
        CPH.TryGetArg("rawInput", out string message);
        string msg = message +"        ";
        int len = msg.Length;
        for(int i=0;i<len;i++)
        {
            if ((msg[i] == Convert.ToChar("+")) && (int.TryParse(Convert.ToString(msg[i+1]), out int valuePos)))  
          {
              //enter string parsing
              int i2=1;
              string parsed_num = "";
            bool periodAllowance=true;
              while(int.TryParse(Convert.ToString(msg[i+i2]), out int valueDummy) || (msg[i+i2] == Convert.ToChar(".")) && (periodAllowance==true))
              
              {   if (msg[i+i2] == Convert.ToChar(".")){periodAllowance=false;}
                  parsed_num += msg[i+i2];
                  i2++;}
            i +=i2;
             float.TryParse(Convert.ToString(parsed_num), out float endValue);
              Console.WriteLine(endValue);
              if ((endValue) > (2)) {endValue = 2;}
              num_reward+=endValue;
              //exit string parsing
          }
          
            if ((msg[i] == Convert.ToChar("-")) && (int.TryParse(Convert.ToString(msg[i+1]), out int valueNeg)))  
          {
              //enter string parsing
              int i2=1;
              string parsed_num = "";
            bool periodAllowance=true;
              while(int.TryParse(Convert.ToString(msg[i+i2]), out int valueDummy) || (msg[i+i2] == Convert.ToChar(".")) && (periodAllowance==true))
              
              {   if (msg[i+i2] == Convert.ToChar(".")){periodAllowance=false;}
                  parsed_num += msg[i+i2];
                  i2++;}
            i +=i2;
             float.TryParse(Convert.ToString(parsed_num), out float endValue);
              Console.WriteLine(endValue);
              if ((endValue) < (-2)) {endValue = -2;}
              num_reward-=endValue;
              //exit string parsing
          }
        }
        //CPH.SendMessage("Rewarded points: " + num_reward, true, true);


        // This text is always added, making the file longer over time
        // if it is not deleted.

        if (stackingReward=true){if (num_reward>2){num_reward=2;}else if (num_reward<-2){num_reward=-2;}}





        string time=Convert.ToString(DateTime.Now.TimeOfDay);
        string currentTime="";
        for(int i3=0; i3<8; i3++)
        {currentTime+=time[i3];}
        

        string prefix="";
        if (num_reward>0){prefix=Convert.ToString("+");}else{prefix=Convert.ToString("");}
        using (StreamWriter sw = File.AppendText(path))
        {
        if (num_reward!=0){sw.WriteLine(prefix + num_reward  + ", " + username + ", " + currentTime +", '" + message + "'");}
         //   sw.WriteLine(dateNew);
        }
        if ((username == "cya666")&&(message == "!results")){
            
            
            const Int32 BufferSize = 128;
    int lineCount=0;
    using (var fileStream = File.OpenRead(path))
    using (var streamReader = new StreamReader(fileStream, Encoding.UTF8, true, BufferSize)) {
    String line;
    int totalNum=0;
    while ((line = streamReader.ReadLine()) != null)
    {
            if (lineCount==0){		// your main code goes here
        string[] initialList = Directory.GetFiles(@"C:/Users\Eop\Desktop\SFX2");
         string bah = String.Join(" ", initialList[0]);
        CPH.ObsSetMediaSourceFile("Stream", "Video Head", bah, 0);
        CPH.ObsSetMediaState("Scene", "Video Head",2,0);
        CPH.ObsSetGdiText("Stream",  "TextWow",  "0", 0);
        CPH.Wait(6000);}
        if (lineCount==1){
            string[] initialList = Directory.GetFiles(@"C:/Users\Eop\Desktop\SFX2");
         string bah = String.Join(" ", initialList[1]);
        CPH.ObsSetMediaSourceFile("Stream", "Video Head", bah, 0);
        
        }
            if (lineCount>1){
             CPH.Wait(400+(100*(1/lineCount)));
             int.TryParse(Convert.ToString(line[1]), out int lineReward);
             if (Convert.ToString(line[0])=="+"){totalNum+=lineReward;}
             if (Convert.ToString(line[0])=="-"){totalNum-=lineReward;}

       
   





             CPH.ObsSetGdiText("Stream",  "TextWow",  totalNum+ Convert.ToString("\n")+line, 0);}
             lineCount+=1;
    }
    CPH.ObsSetMediaState("Scene", "Video Head",1,0);
  }

            
            }	
        if ((username == "cya666")&&(message == "!reset")){CPH.ObsSetGdiText("Stream",  "TextWow", "", 0);}	
    return true;
	}
}