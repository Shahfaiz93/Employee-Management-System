using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

public class ContactController : Controller
{
    [HttpPost]
    public IActionResult Save(Contact contact)
    {
        string filePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "contacts.json");

        List<Contact> contacts = new();

        if (System.IO.File.Exists(filePath))
        {
            string existingData = System.IO.File.ReadAllText(filePath);

            if (!string.IsNullOrEmpty(existingData))
            {
                contacts = JsonSerializer.Deserialize<List<Contact>>(existingData);
            }
        }

        contacts.Add(contact);

        string jsonData =
            JsonSerializer.Serialize(
                contacts,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

        System.IO.File.WriteAllText(filePath, jsonData);

        TempData["Message"] = "Message Sent Successfully";

        return RedirectToAction("Index", "Landing");
    }
}