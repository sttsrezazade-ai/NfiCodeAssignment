using NfiCodeAssignment.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NfiCodeAssignment.Services
{
    public class RobotScheduleValidationService
    {
        public bool ValidateSchedule(string schedule)
        {
            try
            {
                var parsedSchedule = _parseSchedule(schedule);

                foreach (var timeStepA in parsedSchedule.TimeSteps)
                {
                    var robotA = parsedSchedule.Robots.Find(robot => robot.Id == timeStepA.RobotId);

                    var timeStepBList = parsedSchedule.TimeSteps
                        .Where(timeStep => timeStep.RobotId != timeStepA.RobotId && timeStep.Step == timeStepA.Step);

                    foreach (var timeStepB in timeStepBList)
                    {
                        var robotB = parsedSchedule.Robots.Find(robot => robot.Id == timeStepB.RobotId);

                        if (_areRectanglesOverlapping(robotA, timeStepA, robotB, timeStepB))
                        {
                            return false;
                        }
                    }
                }
            }
            catch (InvalidScheduleFormatException ex)
            {
                Console.WriteLine($"Invalid schedule format: {ex.Message}");
                return false;
            }
            catch (ScheduleParsingException ex)
            {
                Console.WriteLine($"Error occurred while parsing the schedule: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                return false;
            }

            return true;
        }

        private ParsedSchedule _parseSchedule(string schedule)
        {
            var parsedSchedule = new ParsedSchedule();

            try
            {
                var lines = schedule
                    .Replace("\r\n", "\n")
                    .Split('\n')
                    .Where(x => !string.IsNullOrWhiteSpace(x) && !x.StartsWith("#"))
                    .ToList();

                int currentLineNumber = 2; // After robot and timeStep count lines
                parsedSchedule.Robots.AddRange(_fetchRobots(lines, ref currentLineNumber));
                parsedSchedule.TimeSteps.AddRange(_fetchTimeSteps(lines, ref currentLineNumber));
            }
            catch (IndexOutOfRangeException ex)
            {
                throw new InvalidScheduleFormatException("Invalid schedule format. Missing required information.", ex);
            }
            catch (FormatException ex)
            {
                throw new InvalidScheduleFormatException("Invalid format for numeric data in the schedule.", ex);
            }
            catch (Exception ex)
            {
                throw new ScheduleParsingException("Error occurred while parsing the schedule.", ex);
            }

            return parsedSchedule;
        }

        private List<Robot> _fetchRobots(List<string> lines, ref int currentLineNumber)
        {
            int totalRobots = int.Parse(lines[0]);

            var robots = new List<Robot>();

            for (int i = 0; i < totalRobots; i++)
            {
                try
                {
                    var robotLine = lines[currentLineNumber++];
                    var robotData = robotLine.Split(',');

                    if (robotData.Length != 3)
                        throw new InvalidScheduleFormatException("Invalid robot data format.");

                    var robotId = robotData[0].Trim();
                    var originX = int.Parse(robotData[1].Trim());
                    var originY = int.Parse(robotData[2].Trim());

                    robots.Add(new Robot(robotId, originX, originY));
                }
                catch (FormatException ex)
                {
                    throw new InvalidScheduleFormatException("Invalid format for numeric data in the robot data.", ex);
                }
                catch (Exception ex)
                {
                    throw new ScheduleParsingException("Error occurred while fetching robot data from the schedule.", ex);
                }
            }

            return robots;
        }

        private List<TimeStep> _fetchTimeSteps(List<string> lines, ref int currentLineNumber)
        {
            int totalRobots = int.Parse(lines[0]);
            int totalSteps  = int.Parse(lines[1]);

            var timeSteps = new List<TimeStep>();

            for (int i = 0; i < totalSteps * totalRobots; i++)
            {
                try
                {
                    var stepLine = lines[currentLineNumber++];
                    var stepData = stepLine.Split(',');

                    if (stepData.Length != 4)
                        throw new InvalidScheduleFormatException("Invalid time step data format.");

                    var timeStep = int.Parse(stepData[0].Trim());
                    var robotId = stepData[1].Trim();
                    var positionX = int.Parse(stepData[2].Trim());
                    var positionY = int.Parse(stepData[3].Trim());

                    timeSteps.Add(new TimeStep(timeStep, robotId, positionX, positionY));
                }
                catch (FormatException ex)
                {
                    throw new InvalidScheduleFormatException("Invalid format for numeric data in the time step data.", ex);
                }
                catch (Exception ex)
                {
                    throw new ScheduleParsingException("Error occurred while fetching time step data from the schedule.", ex);
                }
            }

            return timeSteps;
        }

        private bool _areRectanglesOverlapping(Robot robotA, TimeStep timeStepA, Robot robotB, TimeStep timeStepB)
        {
            var rectA = new Rectangle(robotA.OriginX, robotA.OriginY, timeStepA.PositionX, timeStepA.PositionY);
            var rectB = new Rectangle(robotB.OriginX, robotB.OriginY, timeStepB.PositionX, timeStepB.PositionY);

            return rectA.Left <= rectB.Right
                && rectA.Right >= rectB.Left
                && rectA.Top >= rectB.Bottom
                && rectA.Bottom <= rectB.Top;
        }
    }
}
