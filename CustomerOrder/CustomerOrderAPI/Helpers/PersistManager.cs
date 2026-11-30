namespace CustomerOrderAPI.Helpers;
using CustomerOrder.Entities;
using System.Collections.Generic;
using System.Text.Json;

public class PersistManager
{
    public static List<Customer> Load(string filePath)
    {
        List<Customer> Allcustomers = new List<Customer>();
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            Allcustomers = JsonSerializer.Deserialize<List<Customer>>(json);
        }
        return Allcustomers;  
    }

    public static bool Dump(string filePath, List<Customer> Allcustomers)
    {
        Boolean status = false;
        try
        {
            string json = JsonSerializer.Serialize(Allcustomers, JsonSerializerOptions.Default);
            File.WriteAllText(filePath, json);
            status = true;
        }
        catch (Exception exp)
        {
           
           
        }
        finally
        {
            
            
        }
        return status;
        
    }
    
}