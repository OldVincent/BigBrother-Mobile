// using System.Numerics;
// using OpenAI;
// using SpotSharp;
// using SpotSharp.Modules;
//
// namespace BigBrother.Plugins;
//
// public static class SpotPlugin
// {
//     private static SpotRobot _robot = null!;
//
//     [Function]
//     public static async Task ConnectToSpot()
//     {
//         _robot = SpotRobot.Connect(new Uri("192.168.80.3"), "Test");
//         await _robot.Authenticate("leus", "leusleusleus");
//     }
//
//     [Function]
//     public static async Task DockSpot()
//     {
//         await _robot.GetModule<LeaseManager>().AcquireByForce(LeasePart.Body);
//         await _robot.GetModule<KeepAlive>().CheckIn();
//         await _robot.GetModule<PowerController>().SetMotorPower(true);
//         await _robot.GetModule<DockManager>().Dock(521);
//     }
//
//     [Function]
//     public static async Task UndockSpot()
//     {
//         await _robot.GetModule<LeaseManager>().AcquireByForce(LeasePart.Body);
//         await _robot.GetModule<KeepAlive>().CheckIn();
//         await _robot.GetModule<PowerController>().SetMotorPower(true);
//         await _robot.GetModule<DockManager>().Undock();
//     }
//
//     [Function("Ask Spot to move forward specific meters. When you want to ask Spot to move backward, set the meters to a negative number.")]
//     public static async Task SpotMoveForward(double meters)
//     {
//         await _robot.GetModule<LeaseManager>().AcquireByForce(LeasePart.Body);
//         await _robot.GetModule<KeepAlive>().CheckIn();
//         await _robot.GetModule<PowerController>().SetMotorPower(true);
//         await _robot.GetModule<Locomotion>().Move(
//             new Vector2(0.5f, 0), 0, TimeSpan.FromSeconds(meters / 0.5)
//         );
//     }
//     
//     [Function("Ask Spot to move specific meters to the left. When you want to ask Spot to move to the right, set the meters to a negative number.")]
//     public static async Task SpotMoveToLeft(double meters)
//     {
//         await _robot.GetModule<LeaseManager>().AcquireByForce(LeasePart.Body);
//         await _robot.GetModule<KeepAlive>().CheckIn();
//         await _robot.GetModule<PowerController>().SetMotorPower(true);
//         await _robot.GetModule<Locomotion>().Move(
//             new Vector2(0, 0.5f), 0, TimeSpan.FromSeconds(meters / 0.5)
//         );
//     }
// }