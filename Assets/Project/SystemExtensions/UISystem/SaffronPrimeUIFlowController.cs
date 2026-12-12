using SaffronLibrary.Prime.Systems.Application;
using SaffronLibrary.Prime.Systems.Bus;
using SaffronLibrary.Prime.Systems.Requests;
using SaffronLibrary.Prime.Systems.Requests.Interfaces;
using SaffronLibrary.Prime.Systems.UI;
using SaffronLibrary.Prime.Systems.Commands.Interfaces;

/// <summary>
/// Purpose:
/// Saffron Prime's UI domain flow controller, registering UI components and routing UI commands to them.
///
/// Responsibilities:
/// - Provide SaffronPrimeUISystemCoordinator, which turns input events into UI events.
/// - Register UI components and route UI commands to them, through the base UIFlowController.
///
/// Usage:
/// - Set it with SetPrimeSystems in SaffronPrimeInitializationManager.RegisterSystems, since UI has no default.
/// </summary>
public class SaffronPrimeUIFlowController : UIFlowController, IRequestHandler
{
    /// <summary>
    /// Saffron Prime's UI coordinator, which turns input events into UI events.
    /// </summary>
    protected override UISystemCoordinator coordinator { get; } = new SaffronPrimeUISystemCoordinator();

    private RequestDispatcher dispatcher => ServiceLocator.GetBusRegistry().RequestDispatcher;

    public override void Init()
    {
        base.Init();

        dispatcher.Register(Domain, HandleRequest);
    }

    public void HandleRequest(IRequest req)
    {
        var verb = (UIRequestVerb)req.Verb;

        switch (verb)
        {
            case UIRequestVerb.Open:
                HandleOpenRequest(req);
                break;
        }
    }

    private void HandleOpenRequest(IRequest request)
    {
        if (request.Payload is ICommand openCommand)
        {
            BusUtility.Send(openCommand);

            dispatcher.Reply(Response.Accepted(request));
        }
        else
        {
            dispatcher.Reply(Response.Rejected(request, "Open request has no command attached."));
        }
    }
}