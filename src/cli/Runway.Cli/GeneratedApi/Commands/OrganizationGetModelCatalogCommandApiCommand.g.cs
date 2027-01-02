#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Runway.Cli.GeneratedApi.Commands;

internal static partial class OrganizationGetModelCatalogCommandApiCommand
{
    private static Option<global::Runway.GetModelCatalogIncludeSchema?> IncludeSchema { get; } = new(
        name: @"--include-schema")
    {
        Description = @"When `true`, include a draft-2020-12 JSON Schema (`inputSchema`) for each `available` advertised entry. Covers static request shape; submit-time asset, cross-field, and policy checks still apply.",
    };

    private static Option<global::Runway.GetModelCatalogIncludePrice?> IncludePrice { get; } = new(
        name: @"--include-price")
    {
        Description = @"When `true`, include advertised credit pricing (`price`) for each `available` advertised entry.",
    };

    private static Option<string?> Endpoint { get; } = new(
        name: @"--endpoint")
    {
        Description = @"Filter entries to a single generation endpoint path (for example `/v1/text_to_image`). Returns 400 if the endpoint is unknown.",
    };

    private static Option<string?> Model { get; } = new(
        name: @"--model")
    {
        Description = @"Filter entries to a single `model` request name (for example `gen4_image`).",
    };

    private static Option<string> XRunwayVersion { get; } = new(
        name: @"--x-runway-version")
    {
        Description = @"The version of the RunwayML API being used. You can read more about versioning [here](/api-details/versioning).",
        DefaultValueFactory = _ => "2024-11-06",
    };

                    private static string FormatResponse(ParseResult parseResult, global::Runway.GetModelCatalogResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
                    {
                        string? text = null;
                        CustomizeResponseText(parseResult, value, ref text);
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            return text;
                        }

                        var hints = new Dictionary<string, CliFormatHint>(StringComparer.OrdinalIgnoreCase)
                        {
                        };
                        CustomizeResponseFormatHints(hints);
                        return CliRuntime.FormatHumanReadable(value, context, truncateLongStrings, hints);
                    }

                    static partial void CustomizeResponseText(ParseResult parseResult, global::Runway.GetModelCatalogResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"get-model-catalog", @"List available models
List the endpoints and `model` values the organization associated with the API key has access to, grouped by model. An entry is `available` when model admission, the check a request makes on its `model` value before reading the body, accepts that value on that endpoint for the organization now, and `gated` with a reason when admission refuses it for a workspace policy or because the task it runs has been retired. A `model` value admission refuses for any other reason, such as no access or a release that has not reached the organization, has no entry. Deprecated and retired `model` values have no entry, and a request for a retired one is refused with a sunset error. A `model` value not yet announced has an entry only when admission accepts it, listed in `ungroupedEntries` and never `gated`. Checks that depend on the caller, the request or the moment run afterwards, at submission, and refuse with their own errors: the caller's region, the organization's country lock, daily task limits, credits, and provider outages.");
                        command.Options.Add(IncludeSchema);
                        command.Options.Add(IncludePrice);
                        command.Options.Add(Endpoint);
                        command.Options.Add(Model);
                        command.Options.Add(XRunwayVersion);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var includeSchema = parseResult.GetValue(IncludeSchema);
                        var includePrice = parseResult.GetValue(IncludePrice);
                        var endpoint = parseResult.GetValue(Endpoint);
                        var model = parseResult.GetValue(Model);
                        var xRunwayVersion = parseResult.GetRequiredValue(XRunwayVersion);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Organization.GetModelCatalogAsync(
                                    includeSchema: includeSchema,
                                    includePrice: includePrice,
                                    endpoint: endpoint,
                                    model: model,
                                    xRunwayVersion: xRunwayVersion,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                await CliRuntime.WriteResponseAsync(
                                    parseResult,
                                    response,
                                    global::Runway.SourceGenerationContext.Default,
                                    FormatResponse,
                                    cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}