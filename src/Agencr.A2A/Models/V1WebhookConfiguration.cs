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

using System.ComponentModel.DataAnnotations;

namespace Agencr.A2A.Models;

/// <summary>
/// Represents the configuration for a webhook integration.
/// </summary>
[Description("Represents the configuration for a webhook integration.")]
[DataContract]
public sealed record V1WebhookConfiguration
{

    /// <summary>
    /// Gets the configuration of the webhook endpoint.
    /// </summary>
    [Description("The configuration of the webhook endpoint.")]
    [Required]
    [DataMember(Order = 1, Name = "endpoint"), JsonPropertyOrder(1), JsonPropertyName("endpoint")]
    public required V1WebhookEndpointConfiguration Endpoint { get; init; }

    /// <summary>
    /// Gets a key/value map of headers, if any, to include in the webhook request.
    /// </summary>
    [Description("A key/value map of headers, if any, to include in the webhook request.")]
    [DataMember(Order = 2, Name = "headers"), JsonPropertyOrder(2), JsonPropertyName("headers")]
    public IReadOnlyDictionary<string, V1ValueBinding>? Headers { get; init; }

}
