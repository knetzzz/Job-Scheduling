using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSA_Activity_2._4
{
    internal class Program
    {
        static void Main(string[] args)
            {

                Queue<string> jobs = new Queue<string>();
                int finished = 0;
                int choice;
                Console.WriteLine("Welcome to my JOB SCHEDULING");

            do
                {
                    Console.WriteLine("\nChoose what you want to do?");
                    Console.WriteLine("1 - NEW JOB");
                    Console.WriteLine("2 - FINISH JOB");
                    Console.WriteLine("3 - SEARCH JOB");
                    Console.WriteLine("4 - CURRENT JOB");
                    Console.WriteLine("5 - DISPLAY ALL JOBS");
                    Console.WriteLine("6 - COUNT JOBS");
                    Console.WriteLine("7 - EXIT");
                    Console.Write("Enter code: ");
                    choice = int.Parse(Console.ReadLine());

                    Console.WriteLine();

                    switch (choice)
                    {
                        case 1:
                            Console.Write("Enter new job: ");
                            string newJob = Console.ReadLine();
                            jobs.Enqueue(newJob);
                            Console.WriteLine("New job has been added!");
                            break;

                        case 2:
                            if (jobs.Count > 0)
                            {
                                jobs.Dequeue();
                                finished++;
                                Console.WriteLine("The current job has been marked FINISH.");
                                Console.WriteLine("Total number of finished job: " + finished);
                            }
                            else
                            {
                                Console.WriteLine("No job to finish.");
                            }
                            break;

                        case 3:
                            Console.Write("Enter job to search: ");
                            string searchJob = Console.ReadLine();
                            if (jobs.Contains(searchJob))
                                Console.WriteLine("Job found!");
                            else
                                Console.WriteLine("Job not found.");
                            break;

                        case 4:
                            if (jobs.Count > 0)
                                Console.WriteLine("Current job: " + jobs.Peek());
                            else
                                Console.WriteLine("No current job.");
                            break;

                        case 5:
                            if (jobs.Count > 0)
                            {
                                Console.WriteLine("List of jobs:");
                                foreach (string job in jobs)
                                    Console.WriteLine("- " + job);
                            }
                            else
                            {
                                Console.WriteLine("No JOB on the list.");
                            }
                            break;

                        case 6:
                            Console.WriteLine("Total number of jobs: " + jobs.Count);
                            break;

                        case 7:
                            Console.WriteLine("Exiting program...");
                            break;

                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                    }

                } while (choice != 7);
            }
        }
    }