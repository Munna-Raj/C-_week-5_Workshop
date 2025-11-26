using System;

class Program
{
    static void Main(string[] args)
    {
        ElectronicsStore store = new ElectronicsStore();

        // Creating objects
        Laptop laptop = new Laptop("Dell", 1200, 16);
        Smartphone phone = new Smartphone("Samsung", 900, 108);

        // Adding devices to store
        store.AddDevice(laptop);
        store.AddDevice(phone);

        // Display all device details
        store.ShowAllDeviceDetails();
    }
}
