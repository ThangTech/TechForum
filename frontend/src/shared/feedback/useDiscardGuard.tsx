import { useState, type ReactNode } from 'react'
import { useTranslation } from 'react-i18next'
import { ConfirmDialog } from './ConfirmDialog'

// Asks "Bỏ nội dung đang nhập?" before a form dialog is closed with something typed in it.
// Use requestClose for Esc and for the Cancel button, and render discardDialog next to the dialog.
// A form that is saved is closed by its owner and does not go through here.
export const useDiscardGuard = (isDirty: boolean, onClose: () => void): { requestClose: () => void; discardDialog: ReactNode } => {
  const { t } = useTranslation()
  const [isAsking, setIsAsking] = useState(false)

  const requestClose = () => {
    if (isDirty) setIsAsking(true)
    else onClose()
  }

  const discardDialog = (
    <ConfirmDialog
      cancelLabel={t('discard.keepTyping')}
      confirmLabel={t('discard.discard')}
      description={t('discard.description')}
      isOpen={isAsking}
      onCancel={() => setIsAsking(false)}
      onConfirm={() => {
        setIsAsking(false)
        onClose()
      }}
      title={t('discard.title')}
    />
  )

  return { requestClose, discardDialog }
}
