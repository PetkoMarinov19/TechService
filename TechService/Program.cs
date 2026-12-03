using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using TechService.Data;
using TechService.Models;

namespace TechService
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            using var context = new TechServiceDbContext();

            if (!context.Customers.Any())
            {
                var customers = new List<Customer>
                {
                    new Customer
                    {
                        Name = "Иван Петров",
                        Phone = "0898898898",
                    },
                    new Customer
                    {
                        Name = "Мария Георгиева",
                        Phone = null,
                    },
                    new Customer
                    {
                        Name = "Николай Димитров",
                        Phone = null,
                    },
                };

                var devices = new List<Device>
                {
                    new Device
                    {
                        Brand = "Lenovo",
                        Model = "ThinkPad T480",
                        SerialNumber = "LT480-001",
                        Customer = customers[0],
                    },
                    new Device
                    {
                        Brand = "Dell",
                        Model = "OptiPlex 7070",
                        SerialNumber = "DO7070-002",
                        Customer = customers[0],
                    },
                    new Device
                    {
                        Brand = "HP",
                        Model = "Pavilion 15",
                        SerialNumber = "HP15-003",
                        Customer = customers[1],
                    },
                    new Device
                    {
                        Brand = "Asus",
                        Model = "VivoBook 15",
                        SerialNumber = "AV15-004",
                        Customer = customers[1],
                    },
                    new Device
                    {
                        Brand = "Acer",
                        Model = "Aspire 5",
                        SerialNumber = null,
                        Customer = customers[2],
                    },
                };

                var repairOrders = new List<RepairOrder>
                {
                    new RepairOrder
                    {
                        Device = devices[0],
                        ReportedProblem = "Прегрява и се изключва при натоварване.",
                        CreatedOn = new DateTime(2026, 11, 2),
                        IsCompleted = true,
                    },
                    new RepairOrder
                    {
                        Device = devices[0],
                        ReportedProblem = "Вентилаторът издава силен шум.",
                        CreatedOn = new DateTime(2026, 11, 20),
                        IsCompleted = false,
                    },
                    new RepairOrder
                    {
                        Device = devices[1],
                        ReportedProblem = "Операционната система не стартира.",
                        CreatedOn = new DateTime(2026, 11, 5),
                        IsCompleted = true,
                    },
                    new RepairOrder
                    {
                        Device = devices[2],
                        ReportedProblem = "Появява се син екран при работа.",
                        CreatedOn = new DateTime(2026, 11, 23),
                        IsCompleted = false,
                    },
                    new RepairOrder
                    {
                        Device = devices[3],
                        ReportedProblem = "Батерията не се зарежда.",
                        CreatedOn = new DateTime(2026, 11, 25),
                        IsCompleted = false,
                    },
                    new RepairOrder
                    {
                        Device = devices[4],
                        ReportedProblem = "Устройството работи много бавно.",
                        CreatedOn = new DateTime(2026, 11, 10),
                        IsCompleted = true,
                    },
                };

                var repairTasks = new List<RepairTask>
                {
                    new RepairTask
                    {
                        RepairOrder = repairOrders[0],
                        Description = "Почистване на охлаждането",
                        Price = 40.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[0],
                        Description = "Смяна на термопаста",
                        Price = 25.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[1],
                        Description = "Диагностика на вентилатора",
                        Price = 30.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[1],
                        Description = "Смяна на вентилатор",
                        Price = 70.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[2],
                        Description = "Преинсталация на операционната система",
                        Price = 60.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[2],
                        Description = "Инсталиране на драйвери",
                        Price = 20.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[3],
                        Description = "Диагностика на хардуера",
                        Price = 25.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[3],
                        Description = "Тест на оперативната памет",
                        Price = 15.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[4],
                        Description = "Ремонт на буксата за зареждане",
                        Price = 80.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[4],
                        Description = "Почистване на платката",
                        Price = 30.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[5],
                        Description = "Смяна на SSD",
                        Price = 50.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[5],
                        Description = "Клониране на данните",
                        Price = 40.00m,
                    },
                };

                context.Customers.AddRange(customers);
                context.Devices.AddRange(devices);
                context.RepairOrders.AddRange(repairOrders);
                context.RepairTasks.AddRange(repairTasks);

                context.SaveChanges();

                Console.WriteLine("Данните са записани успешно!");
            }
            else
            {
                Console.WriteLine("Данните вече са въведени в базата.");
            }

            ////////////////////////////////////////////////////////////////////////////////

            // =========================================================================
            // 6. СПРАВКИ С EF CORE
            // =========================================================================

            // 1. Всички клиенти и устройствата на всеки клиент
            Console.WriteLine("=== 1. КЛИЕНТИ И ТЕХНИТЕ УСТРОЙСТВА ===");
            var customersWithDevices = context.Customers
                .Include(c => c.Devices)
                .ToList();

            foreach (var customer in customersWithDevices)
            {
                Console.WriteLine($"Клиент: {customer.Name} (Тел: {customer.Phone ?? "няма"})");
                foreach (var device in customer.Devices)
                {
                    Console.WriteLine($"   - {device.Brand} {device.Model} (S/N: {device.SerialNumber ?? "няма"})");
                }
            }
            Console.WriteLine();

            // 2. Незавършените заявки с име на клиента, марка и модел, проблем и дата
            Console.WriteLine("=== 2. НЕЗАВЪРШЕНИ ЗАЯВКИ ===");
            var incompleteOrders = context.RepairOrders
                .Where(ro => !ro.IsCompleted)
                .Select(ro => new
                {
                    CustomerName = ro.Device.Customer.Name,
                    DeviceBrand = ro.Device.Brand,
                    DeviceModel = ro.Device.Model,
                    Problem = ro.ReportedProblem,
                    CreatedOn = ro.CreatedOn
                })
                .ToList();

            foreach (var order in incompleteOrders)
            {
                Console.WriteLine($"Клиент: {order.CustomerName} | Устройство: {order.DeviceBrand} {order.DeviceModel}");
                Console.WriteLine($"   Проблем: {order.Problem} | Дата: {order.CreatedOn:dd.MM.yyyy}");
            }
            Console.WriteLine();

            // 3. За всяка заявка изведете дейностите и изчислете общата цена
            Console.WriteLine("=== 3. ЗАЯВКИ, ДЕЙНОСТИ И ОБЩА ЦЕНА ===");
            var ordersWithTasks = context.RepairOrders
                .Include(ro => ro.Device)
                .Include(ro => ro.RepairTasks)
                .ToList();

            foreach (var order in ordersWithTasks)
            {
                decimal totalPrice = order.RepairTasks.Sum(rt => rt.Price);
                Console.WriteLine($"Заявка #{order.Id} ({order.Device.Brand} {order.Device.Model}) - Обща цена: {totalPrice:F2} лв.");

                foreach (var task in order.RepairTasks)
                {
                    Console.WriteLine($"   * {task.Description}: {task.Price:F2} лв.");
                }
            }
            Console.WriteLine();

            // 4. История на ремонтите на Lenovo ThinkPad T480 със сериен номер LT480-001
            Console.WriteLine("=== 4. ИСТОРИЯ НА LENOVO THINKPAD T480 (LT480-001) ===");
            var thinkPadHistory = context.RepairOrders
                .Include(ro => ro.RepairTasks)
                .Where(ro => ro.Device.Brand == "Lenovo"
                          && ro.Device.Model == "ThinkPad T480"
                          && ro.Device.SerialNumber == "LT480-001")
                .OrderBy(ro => ro.CreatedOn)
                .ToList();

            foreach (var order in thinkPadHistory)
            {
                string status = order.IsCompleted ? "Завършена" : "В процес";
                Console.WriteLine($"Дата: {order.CreatedOn:dd.MM.yyyy} | Статус: {status} | Проблем: {order.ReportedProblem}");

                foreach (var task in order.RepairTasks)
                {
                    Console.WriteLine($"   - {task.Description} ({task.Price:F2} лв.)");
                }
            }


        }
    }
}
