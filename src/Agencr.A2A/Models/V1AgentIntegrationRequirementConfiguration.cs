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
/// Represents the configuration for an agent's integration requirement.
/// </summary>
[Description("Represents the configuration for an agent's integration requirement.")]
[DataContract]
public sealed record V1AgentIntegrationRequirementConfiguration
{

    /// <summary>
    /// Gets the webhook configuration for the integration, if any.
    /// </summary>
    [Description("The webhook configuration for the integration, if any.")]
    [DataMember(Order = 1, Name = "webhook"), JsonPropertyOrder(1), JsonPropertyName("webhook")]
    public V1WebhookConfiguration? Webhook { get; init; }

    /// <summary>
    /// Gets a list of values, if any, that the agent requires for the integration.
    /// </summary>
    [Description("A list of values, if any, that the agent requires for the integration.")]
    [DataMember(Order = 2, Name = "values"), JsonPropertyOrder(2), JsonPropertyName("values")]
    public IReadOnlyCollection<V1ValueBinding>? Values { get; init; }

}
