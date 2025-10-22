// Copyright © 2025-Present AgencR. All rights reserved.
//
// Licensed under the AgencR End User License Agreement (EULA).
// You may not use this file except in compliance with the License.
// A copy of the License is included with this distribution, and
// may also be obtained from AgencR upon request.
//
// Unless required by applicable law or agreed to in writing,
// software distributed under the License is provided on an
// "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND,
// either express or implied. See the EULA for the specific
// language governing permissions and limitations under the License.

namespace Agencr.A2A.Models;

/// <summary>
/// Represents an integration requirement that an agent depends on within an ecosystem, specifying external systems or services (such as Outlook or Gmail) the agent needs to function properly.
/// </summary>
[Description("Represents an integration requirement that an agent depends on within an ecosystem, specifying external systems or services (such as Outlook or Gmail) the agent needs to function properly.")]
[DataContract]
public sealed record V1AgentIntegrationRequirement
    : V1AgentRequirement
{

    /// <inheritdoc/>
    [IgnoreDataMember, JsonIgnore]
    public override string Type => V1AgentRequirementType.Integration;

    /// <summary>
    /// Gets the unique, human-readable identifier of the integration that is required by the agent.
    /// </summary>
    [Description("The unique, human-readable identifier of the integration that is required by the agent.")]
    [DataMember(Order = 1, Name = "reference"), JsonPropertyOrder(1), JsonPropertyName("reference")]
    public required string Reference { get; init; }

    /// <summary>
    /// Gets the configuration for the integration requirement, if any.
    /// </summary>
    [Description("The configuration for the integration requirement, if any.")]
    [DataMember(Order = 2, Name = "configuration"), JsonPropertyOrder(2), JsonPropertyName("configuration")]
    public V1AgentIntegrationRequirementConfiguration? Configuration { get; init; }

}
