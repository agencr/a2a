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

namespace Agencr.A2A;

/// <summary>
/// Enumerates value destination types.
/// </summary>
public static class V1ValueDestinationType
{

    /// <summary>
    /// Indicates an environment variable destination.
    /// </summary>
    public const string EnvironmentVariable = "env";
    /// <summary>
    /// Indicates a file destination.
    /// </summary>
    public const string Secret = "secret";

    /// <summary>
    /// Gets an <see cref="IEnumerable{T}"/> containing all supported values.
    /// </summary>
    /// <returns>A new <see cref="IEnumerable{T}"/> containing all supported values.</returns>
    public static IEnumerable<string> AsEnumerable()
    {
        yield return EnvironmentVariable;
        yield return Secret;
    }

}