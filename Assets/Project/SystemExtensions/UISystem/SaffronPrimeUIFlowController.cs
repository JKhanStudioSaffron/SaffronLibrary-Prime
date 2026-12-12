using SaffronLibrary.Prime.Systems.Application;
using SaffronLibrary.Prime.Systems.Bus;
using SaffronLibrary.Prime.Systems.Requests;
using SaffronLibrary.Prime.Systems.Requests.Interfaces;
using SaffronLibrary.Prime.Systems.UI;
using SaffronLibrary.Prime.Systems.Commands.Interfaces;

/// <summary>
/// Purpose:
/// Saffron Prime's UI domain flow controller, registering UI components, routing UI commands to them,
/// and handling UI requests.
///
/// Responsibilities:
/// - Provide SaffronPrimeUISystemCoordinator, which turns input events into UI events.
/// - Register UI components and route UI commands to them, through the base UIFlowController.
/// - Handle UI Open requests by sending the command they carry, and reply whether it was accepted.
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

    /// <summary>
    /// The active RequestDispatcher, resolved from the service locator on each access.
    /// Used to register for UI requests and to reply to them.
    /// </summary>
    private RequestDispatcher dispatcher => ServiceLocator.GetBusRegistry().RequestDispatcher;

    /// <summary>
    /// Runs the base UI setup, then registers as the UI domain's request handler.
    /// </summary>
    public override void Init()
    {
        base.Init();

        dispatcher.Register(Domain, HandleRequest);
    }

    /// <summary>
    /// Routes a UI request by its verb. Handles Open, and ignores any other verb.
    /// </summary>
    /// <param name="req">The UI request to handle.</param>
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

    /// <summary>
    /// Sends the command carried by an Open request, such as opening the results panel, and replies Accepted.
    /// Replies Rejected if the request carries no command.
    /// </summary>
    /// <param name="request">The Open request to handle.</param>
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