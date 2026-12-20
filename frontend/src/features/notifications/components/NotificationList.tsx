import type { NotificationPage } from '../types/notifications'
import { EmptyPanel } from '../../../shared/components/EmptyPanel'
import { Pager } from '../../../shared/components/Pager'
import { Panel } from '../../../shared/components/Panel'
import { PanelList } from '../../../shared/components/PanelList'
import { useTranslation } from 'react-i18next'
import { NotificationRow } from './NotificationRow'

interface NotificationListProps {
  data: NotificationPage
  busyId: string | null
  onOpen: (id: string, link: string, isRead: boolean) => void
  onPageChange: (page: number) => void
}

export const NotificationList = ({ data, busyId, onOpen, onPageChange }: NotificationListProps) => {
  const { t } = useTranslation('notifications')
  if (data.items.length === 0) {
    return <EmptyPanel>{t('empty')}</EmptyPanel>
  }

  return (
    <>
      <Panel>
        <PanelList>
          {data.items.map((item) => (
            <li key={item.id}>
              <NotificationRow isBusy={busyId === item.id} item={item} onOpen={() => onOpen(item.id, item.link, item.readAtUtc !== null)} />
            </li>
          ))}
        </PanelList>
      </Panel>
      <Pager onChange={onPageChange} page={data.page} totalPages={data.totalPages} />
    </>
  )
}
