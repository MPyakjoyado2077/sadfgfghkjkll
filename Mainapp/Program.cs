using Domain.Entities;
using Infrastructure.Services;

 var customerservice = new CustomerService();
// var customer = new Customer { FullName = "Miran" };
//  await customerservice.CreateCustomerAsync(customer);
// var customer2 = new Customer { FullName = "Abdu" };
// await customerservice.CreateCustomerAsync(customer2);
 var customer3 = new Customer {Id=3, FullName = "Amin" };
// await customerservice.CreateCustomerAsync(customer3);
// var customer4 = new Customer { FullName = "Aziz" };
// await customerservice.CreateCustomerAsync(customer4);
// var customer5 = new Customer { FullName = "Akram" };
// await customerservice.CreateCustomerAsync(customer5);

// foreach (var item in await customerservice.GetAllCustomerAsync())
// {
//     System.Console.WriteLine($"{item.Id} {item.FullName}");
// }
// await customerservice.DeleteCustomerAsync(2);
 System.Console.WriteLine( await customerservice.UpdateCustomerAsync(customer3));
 System.Console.WriteLine(await customerservice.GetByIdCustomerAsync(5));
