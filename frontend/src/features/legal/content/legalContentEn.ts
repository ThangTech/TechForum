import { contactEmail } from '../../../shared/layout/footerLogic'
import type { LegalDocument } from './legalContent'

// Bản tiếng Anh của legalContent.ts. Sửa nội dung một bản thì sửa cả bản kia để hai bản luôn nói cùng một điều.
export const privacyPolicyEn: LegalDocument = {
  title: 'Privacy policy',
  description: 'How TechForum collects, uses and protects your personal information.',
  updatedOn: '2026-11-25',
  sections: [
    {
      heading: '1. Scope',
      paragraphs: [
        'This policy applies when you visit TechForum, sign up for an account or post content. By using the site, you agree to the way we handle information as described below.',
      ],
    },
    {
      heading: '2. Information we collect',
      items: [
        'Information you give us: your email, display name, password, profile picture and any profile details you fill in.',
        'Information from linked accounts: when you sign in with Google, we receive your email and name from Google. We never receive your Google password.',
        'Content you create: articles, questions, answers, drafts, images, videos and interactions such as votes, saves, follows and reports.',
        'Technical information needed to run the site: session data, post views and connection details used to prevent abuse.',
      ],
    },
    {
      heading: '3. How we use it',
      items: [
        'To provide and maintain your account and keep you signed in.',
        'To show the content you post to the community and send notifications about your activity.',
        'To send necessary emails such as account verification and password resets. We do not send marketing emails.',
        'To moderate content, handle reports and keep the community safe.',
        'To detect and prevent fraud, spam and abuse.',
        'To improve the quality and experience of the site.',
      ],
    },
    {
      heading: '4. Cookies',
      paragraphs: [
        'We only use cookies and browser storage that the site needs to work: keeping you signed in, remembering your choices (such as the light/dark theme and the language) and counting post views. We do not use advertising cookies or track you on other websites.',
        'You can delete or block cookies in your browser settings, but some features such as signing in will then stop working.',
      ],
    },
    {
      heading: '5. Sharing information',
      paragraphs: [
        'We do not sell or rent your personal information. It is only shared in the following cases:',
      ],
      items: [
        'Public content: articles, answers, display names, profile pictures and public profiles can be seen by everyone. Your email is never shown publicly.',
        'Service providers: partners who help us store data, host images and videos, send emails, verify sign-ins and moderate content automatically. They may only process information as we instruct and for that purpose.',
        'AI assistant: when you ask the AI assistant, your question and the post you are reading are sent to Google Gemini to create the answer. Google may use this data to improve its services under its own terms, so do not put personal information in your questions. We do not store the conversation.',
        'Legal requests: when a competent authority requests it as required by law.',
      ],
    },
    {
      heading: '6. How long we keep it',
      items: [
        'Account information and content are kept while the account is active, or until you ask us to delete them.',
        'Accounts that sign up but never verify their email are deleted automatically after 7 days.',
        'Data that is no longer needed, such as uploaded files that were never used or expired sessions, is cleaned up regularly.',
      ],
    },
    {
      heading: '7. Your rights',
      paragraphs: ['Under personal data protection law, you have the right to:'],
      items: [
        'View and edit your profile information and content directly on the site.',
        'Ask for a copy of your personal data.',
        'Delete your account yourself on the Account page: your personal data is deleted and your published posts are kept under the name "Deleted user".',
        'Sign out of every device if you think your account was accessed without permission.',
        'Withdraw your consent, for example by unlinking your Google account.',
        `Send requests or complaints to ${contactEmail} from the email you signed up with. We reply within 30 days.`,
      ],
    },
    {
      heading: '8. Security',
      paragraphs: [
        'We use suitable technical and organisational measures to protect your information, such as encrypted connections, never storing passwords in readable form and limiting access to data. Still, no system is completely secure. Keep your password secret and tell us at once if you think your account was accessed without permission. If an incident affects your data, we will tell you by email.',
      ],
    },
    {
      heading: '9. Minors',
      paragraphs: ['If you are under 16, please use TechForum with the consent of a parent or guardian.'],
    },
    {
      heading: '10. Changes to this policy',
      paragraphs: [
        'This policy may be updated from time to time. The date at the top of the page will change accordingly, and important changes will be announced on the site.',
      ],
    },
    {
      heading: '11. Contact',
      paragraphs: [`For any questions about this policy, please write to ${contactEmail}.`],
    },
  ],
}

export const termsOfUseEn: LegalDocument = {
  title: 'Terms of use',
  description: 'The rules for using TechForum and contributing content to the community.',
  updatedOn: '2026-11-25',
  sections: [
    {
      heading: '1. Accepting the terms',
      paragraphs: [
        'By visiting or creating an account on TechForum, you agree to follow these Terms of use and the Privacy policy. If you do not agree, please do not use the site.',
      ],
    },
    {
      heading: '2. Accounts',
      items: [
        'You need to give a valid email and verify it to post content and interact with the community.',
        'You are responsible for keeping your password secret and for all activity on your account.',
        'Do not impersonate others, buy, sell or transfer accounts, or create several accounts to manipulate votes or avoid moderation.',
      ],
    },
    {
      heading: '3. Content rules',
      paragraphs: ['TechForum is a place to share technology knowledge. You may not post or share:'],
      items: [
        'Content that breaks Vietnamese law, insults others, or incites violence, hatred or discrimination.',
        'Pornographic, violent, shocking or otherwise unsuitable content.',
        'Spam, unauthorised advertising, scams, malware or dangerous links.',
        'Other people\'s personal information without their permission.',
        'Content that infringes intellectual property rights. When quoting, always cite the source.',
      ],
    },
    {
      heading: '4. Ownership of content',
      paragraphs: [
        'You keep ownership of the content you post. By posting, you allow TechForum to store, display and distribute it on the site to serve the community. You can edit or delete your content at any time.',
      ],
    },
    {
      heading: '5. Moderation and enforcement',
      items: [
        'Content may be checked automatically before it is posted; inappropriate words may be masked and unsuitable files may be rejected.',
        'Members can report content that breaks the rules. Reported content may be hidden temporarily while it is reviewed.',
        'Depending on how serious it is, administrators may hide or delete content, lock discussions, or suspend or permanently ban offending accounts.',
        `If you think your content was handled by mistake, you can appeal at ${contactEmail}.`,
      ],
    },
    {
      heading: '6. Limitation of liability',
      paragraphs: [
        'Content on TechForum is contributed by members and is for reference only. Check it yourself before applying it to real work or systems. We provide the service as is and do not guarantee that the site will always run without interruption.',
      ],
    },
    {
      heading: '7. Changes to the terms',
      paragraphs: [
        'These terms may be updated from time to time. The date at the top of the page will change accordingly. Continuing to use the site after an update means you accept the new terms.',
      ],
    },
    {
      heading: '8. Contact',
      paragraphs: [`For feedback, complaints or copyright reports, please write to ${contactEmail}.`],
    },
  ],
}
