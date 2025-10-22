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
/// Represents a webhook endpoint's configuration.
/// </summary>
[Description("Represents a webhook endpoint's configuration.")]
[DataContract]
public sealed record V1WebhookEndpointConfiguration
{

    /// <summary>
    /// Gets the destination where the public webhook registration endpoint URL is stored.
    /// This is the external URL that must be registered with the third-party provider so that webhook events can be delivered.
    /// </summary>
    [Required]
    [DataMember(Order = 1, Name = "url"), JsonPropertyOrder(1), JsonPropertyName("url")]
    public required V1ValueDestination Url { get; init; }

    /// <summary>
    /// Gets the relative path on which the webhook handler is listening for incoming webhook events.
    /// </summary>
    [Description("The relative path on which the webhook handler is listening for incoming webhook events.")]
    [Required]
    [DataMember(Order = 2, Name = "path"), JsonPropertyOrder(2), JsonPropertyName("path")]
    public required string HandlerPath { get; init; }

}
