/* eslint-disable react-refresh/only-export-components */
import {
    createContext,
    useContext,
    useEffect,
    useState
} from "react";

import * as signalR from "@microsoft/signalr";
import { useToast } from "@chakra-ui/react";

const NotificationContext = createContext();

export const NotificationProvider = ({ children }) => {
    const [notifications, setNotifications] = useState([]);
    const toast = useToast();

    useEffect(() => {
        const connection = new signalR.HubConnectionBuilder()
            .withUrl("https://localhost:7074/hubs/notifications")
            .withAutomaticReconnect()
            .build();

        connection
            .start()
            .then(() => {
                console.log("SignalR connected");
            })
            .catch(err => {
                console.error("SignalR error:", err);
            });

        connection.on("ReceiveNotification", notification => {
            console.log("Notification:", notification);

            setNotifications(prev => [
                notification,
                ...prev
            ]);

            toast({
                title: "Powiadomienie",
                description:
                    notification.message ??
                    notification,
                status: "info",
                duration: 5000,
                isClosable: true,
            });
        });

        return () => {
            connection.stop();
        };
    }, [toast]); // Dodano toast do tablicy zależności, aby zachować zgodność z regułami Reacta

    return (
        <NotificationContext.Provider
            value={{ notifications }}
        >
            {children}
        </NotificationContext.Provider>
    );
};

export const useNotifications = () =>
    useContext(NotificationContext);