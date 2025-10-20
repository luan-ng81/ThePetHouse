# Email Configuration Setup

This project uses a separate configuration file for email credentials to keep sensitive information out of source control.

## How It Works

- **Web.config** - Contains application settings but references `Web.secrets.config` for email credentials
- **Web.secrets.config** - Contains actual email credentials (NOT in source control)
- **Web.secrets.config.example** - Template file showing what credentials are needed (safe to commit)

## Setup Instructions

### For Development

1. Navigate to the `WebAppTemplate` folder
2. Copy `Web.secrets.config.example` to `Web.secrets.config`:
   ```
   cp Web.secrets.config.example Web.secrets.config
   ```
3. Edit `Web.secrets.config` and replace the placeholder values with your actual credentials

### Gmail Setup

If using Gmail for sending emails:

1. **Enable 2-Factor Authentication** on your Google account
2. **Generate an App Password**:
   - Go to https://myaccount.google.com/apppasswords
   - Select "Mail" and "Other (Custom name)"
   - Copy the generated 16-character password
3. **Update Web.secrets.config**:
   - `emailSMTPURL`: `smtp.gmail.com`
   - `PortNumber`: `587`
   - `emailSMTPUserNameHash`: Your Gmail address
   - `emailSMTPPasswordHash`: The 16-character App Password (no spaces)
   - `emailFromAddress`: Your Gmail address
   - `emailFromName`: Display name for emails
   - `emailAppName`: Your application name

### For Production Deployment

For production environments (Azure, AWS, etc.), use environment-specific configuration:

**Azure App Service:**
- Store credentials in Application Settings (Configuration blade)
- They will override Web.config values

**Other hosting:**
- Use environment variables
- Or maintain a separate Web.secrets.config on the server (never commit it)

## Security Notes

- `Web.secrets.config` is in `.gitignore` and will NOT be committed to git
- Never commit actual passwords or API keys to source control
- Use App Passwords for Gmail (not your regular password)
- Rotate credentials regularly
- Different environments (dev, staging, prod) should use different credentials

## Troubleshooting

**"Configuration section not found"**
- Make sure `Web.secrets.config` exists in the `WebAppTemplate` folder
- Verify the file name matches exactly (case-sensitive)

**"Authentication failed"**
- For Gmail, ensure you're using an App Password, not your regular password
- Verify 2FA is enabled on your Google account
- Check that the email address and password are correct

**Emails not sending**
- Check firewall settings allow outbound SMTP (port 587)
- Verify SMTP settings are correct for your email provider
- Check application logs for detailed error messages
