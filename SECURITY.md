# Security Policy

## Reporting a Vulnerability

The AgencR team and community take security vulnerabilities seriously. Responsible disclosure is highly appreciated, and every effort will be made to acknowledge and address reported issues promptly and transparently.

To report a security issue:

- **Use the GitHub Security Advisory**: Please use the ["Report a Vulnerability"](https://github.com/agencr/a2a/security/advisories/new) tab on GitHub to submit your report.

Once submitted, the AgencR team will acknowledge receipt and outline the next steps. You will be kept informed about investigation progress, fix timelines, and any related security advisories. Additional information or clarification may be requested to ensure a thorough resolution.

---

## Security Best Practices

As a library, AgencR A2A should be integrated and distributed securely within your environment. The following best practices help ensure both library integrity and safe usage within dependent applications or agents.

### Dependency and Supply Chain Security
- Always use verified release artifacts (e.g., official GitHub releases, signed packages).
- Regularly update dependencies to include the latest security patches.
- Use tools like `dotnet list package --vulnerable` or equivalent scanners to detect known vulnerabilities.
- Verify integrity hashes and signatures when fetching dependencies from external registries.

### Secure Build and Distribution
- Use isolated, trusted CI/CD environments when building or publishing the library.
- Never include credentials or secrets in build scripts or configuration files.
- Sign released packages to verify authenticity and integrity.

### Configuration and Secrets Management
- Avoid embedding sensitive data (e.g., API keys, tokens) in configuration files or code.
- Leverage secure configuration sources or environment variables when the library requires credentials to connect to A2A endpoints.
- Sanitize logs to prevent leaking secrets.

### Runtime and Integration Security
- Validate inputs, especially when the library interacts with agent-provided data or external A2A messages.
- Use secure communication channels (e.g., HTTPS/TLS) for all network operations.
- Follow the principle of least privilege when the library is granted access to resources or configurations.

### Logging and Monitoring
- Avoid logging sensitive information such as credentials, tokens, or personally identifiable data.
- Ensure host applications that use the library implement proper monitoring and anomaly detection around library operations.

### Vulnerability Management
- Subscribe to release notifications for AgencR and related dependencies.
- Patch or upgrade to the latest secure version promptly after a vulnerability disclosure.
- Use dependency management tools to automate security updates where possible.

### Incident Response
If you discover a vulnerability in the library:
1. Report it privately using the GitHub Security Advisory system.
2. Do not post public issues until a fix is released and coordinated disclosure has occurred.
3. Follow guidance from the maintainers once mitigation or patches are available.

---

By following these best practices, you help protect both your environment and the broader A2A ecosystem from potential security risks when using AgencR extensions.

---

**Thank you for supporting the security and integrity of the AgencR A2A library.**